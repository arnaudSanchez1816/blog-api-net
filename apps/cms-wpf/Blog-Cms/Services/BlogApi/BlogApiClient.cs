namespace BlogCms.Services.BlogApi
{
	using System.Collections.Specialized;
	using System.Diagnostics.CodeAnalysis;
	using System.Net.Http;
	using System.Net.Http.Headers;
	using System.Net.Http.Json;
	using System.Text.Json;
	using System.Web;
	using global::BlogApi.Contracts.V1.Requests;
	using global::BlogApi.Contracts.V1.Requests.Queries;
	using global::BlogApi.Contracts.V1.Responses;
	using global::BlogApi.Extensions;
	using Models;

	public class BlogApiClient : IBlogApiClient
	{
		private readonly HttpClient _httpClient;

		public BlogApiClient(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<ApiResult<PostResponse>> GetPostAsync(string slug, string accessToken,
			CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage =
				CreateRequestMessage(HttpMethod.Get, $"api/v1/posts/{slug}", accessToken);
			return await SendAsync<PostResponse>(requestMessage, ct);
		}

		public async Task<GetPostsResponse> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null,
			CancellationToken ct = default)
		{
			string url = PreparePostsFetchingUrl("api/v1/posts", filterQuery, paginationQuery);
			GetPostsResponse? getPostsResponse =
				await _httpClient.GetFromJsonAsync<GetPostsResponse>(url, ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public async Task<GetPostsResponse> GetPostsAsync(string accessToken, GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null,
			CancellationToken ct = default)
		{
			string url = PreparePostsFetchingUrl("api/v1/posts", filterQuery, paginationQuery);
			HttpResponseMessage responseMessage = await _httpClient.GetWithBearerAsync(url, accessToken, ct);
			if (responseMessage.IsSuccessStatusCode == false)
			{
				throw new Exception("Failed to get posts");
			}

			GetPostsResponse? getPostsResponse = await responseMessage.Content.ReadFromJsonAsync<GetPostsResponse>(ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public async Task<GetPostsResponse> GetOwnedPostsAsync(string accessToken,
			GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default)
		{
			string url = PreparePostsFetchingUrl("api/v1/users/me/posts", filterQuery, paginationQuery);

			HttpResponseMessage responseMessage = await _httpClient.GetWithBearerAsync(url, accessToken, ct);
			GetPostsResponse? getPostsResponse = await responseMessage.Content.ReadFromJsonAsync<GetPostsResponse>(ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the api.");
		}

		public async Task<TagResponse> CreateTagAsync(string accessToken, CreateTagRequest createTagRequest,
			CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await _httpClient.PostWithBearerAsJsonAsync("api/v1/tags", createTagRequest, accessToken, ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to create tag: {responseMessage}");
			}

			TagResponse? tagResponse = await responseMessage.Content.ReadFromJsonAsync<TagResponse>(ct);
			return tagResponse ?? throw new InvalidOperationException("Empty response from the api");
		}

		public async Task<TagResponse> UpdateTagAsync(string accessToken, string tagSlug,
			UpdateTagRequest updateTagRequest, CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await _httpClient.PutWithBearerAsJsonAsync($"api/v1/tags/{tagSlug}", updateTagRequest, accessToken, ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to update tag: {responseMessage}");
			}

			TagResponse? tagResponse = await responseMessage.Content.ReadFromJsonAsync<TagResponse>(ct);
			return tagResponse ?? throw new InvalidOperationException("Empty response from the api.");
		}

		public async Task DeleteTagAsync(string accessToken, string tagSlug, CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await _httpClient.DeleteWithBearerAsync($"api/v1/tags/{tagSlug}", accessToken, ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to delete tag: {responseMessage}");
			}
		}

		public async Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default)
		{
			GetTagsResponse? getTagsResponse = await _httpClient.GetFromJsonAsync<GetTagsResponse>("api/v1/tags", ct);
			return getTagsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage =
				CreateRequestMessage(HttpMethod.Post, "api/v1/auth/login", content: request);
			return SendAsync<LoginResponse>(requestMessage, ct);
		}

		public Task<ApiResult> LogoutAsync(CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/auth/logout");
			return SendAsync(requestMessage, ct);
		}

		private static string PreparePostsFetchingUrl(string baseUrl, GetPostsFilterQuery? filterQuery,
			PaginationQuery? paginationQuery)
		{
			NameValueCollection queryString = HttpUtility.ParseQueryString(string.Empty);
			if (filterQuery != null)
			{
				if (!string.IsNullOrEmpty(filterQuery.Q))
				{
					queryString["q"] = filterQuery.Q;
				}

				queryString["sortBy"] = filterQuery.SortBy.ToQueryString();
				foreach (string tag in filterQuery.Tags ?? [])
				{
					queryString.Add("tags", tag);
				}
			}

			if (paginationQuery != null)
			{
				queryString["pageNumber"] = paginationQuery.PageNumber.ToString();
				queryString["pageSize"] = paginationQuery.PageSize.ToString();
			}

			string url = baseUrl;
			if (queryString.Count > 0)
			{
				url += $"?{queryString}";
			}

			return url;
		}

		private static HttpRequestMessage CreateRequestMessage(HttpMethod method, [StringSyntax("Uri")] string uri,
			string? accessToken = null, object? content = null)
		{
			HttpRequestMessage requestMessage = new HttpRequestMessage(method, uri);
			if (accessToken is not null)
			{
				requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
			}

			if (content is not null)
			{
				requestMessage.Content = JsonContent.Create(content);
			}

			return requestMessage;
		}

		private async Task<ApiResult> SendAsync(HttpRequestMessage request, CancellationToken ct)
		{
			HttpResponseMessage responseMessage;
			try
			{
				responseMessage = await _httpClient.SendAsync(request, ct);
			}
			catch (HttpRequestException e)
			{
				return new ApiError
				{
					Kind = ApiErrorKind.Network,
					Message = e.Message
				};
			}
			catch (TaskCanceledException) when (ct.IsCancellationRequested == false)
			{
				// Timeout
				return new ApiError
				{
					Kind = ApiErrorKind.Timeout
				};
			}

			using (responseMessage)
			{
				if (responseMessage.IsSuccessStatusCode)
				{
					return ApiResult.Success();
				}

				return await ReadErrorAsync(responseMessage, ct);
			}
		}

		private async Task<ApiResult<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
		{
			HttpResponseMessage response;
			try
			{
				response = await _httpClient.SendAsync(request, ct);
			}
			catch (HttpRequestException e)
			{
				return new ApiError
				{
					Kind = ApiErrorKind.Network,
					Message = e.Message
				};
			}
			catch (TaskCanceledException) when (ct.IsCancellationRequested == false)
			{
				// Timeout
				return new ApiError
				{
					Kind = ApiErrorKind.Timeout
				};
			}

			using (response)
			{
				if (response.IsSuccessStatusCode)
				{
					T? content = await response.Content.ReadFromJsonAsync<T>(ct);
					return content ??
							throw new InvalidOperationException(
								$"API returned an empty body for {request.RequestUri}.");
				}

				return await ReadErrorAsync(response, ct);
			}
		}

		private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
		{
			ProblemDetailsDto? problem = null;
			if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
			{
				try
				{
					problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>(ct);
				}
				catch (JsonException)
				{
					// Can't parse the error body
				}
			}

			int status = (int)response.StatusCode;
			ApiErrorKind kind = status switch
			{
				400 or 422 => ApiErrorKind.BadRequest,
				401 => ApiErrorKind.Unauthorized,
				403 => ApiErrorKind.Forbidden,
				404 => ApiErrorKind.NotFound,
				409 => ApiErrorKind.Conflict,
				429 => ApiErrorKind.TooManyRequests,
				>= 500 => ApiErrorKind.ServerError,
				_ => ApiErrorKind.Unexpected
			};

			return new ApiError
			{
				Kind = kind,
				Message = problem?.Detail ?? problem?.Title,
				StatusCode = status,
				ValidationErrors = problem?.Errors,
				RetryAfter = response.Headers.RetryAfter?.Delta
			};
		}
	}
}