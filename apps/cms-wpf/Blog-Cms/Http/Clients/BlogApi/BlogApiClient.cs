namespace BlogCms.Http.Clients
{
	using System.Collections.Specialized;
	using System.Net.Http;
	using System.Net.Http.Json;
	using System.Web;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;
	using BlogApi.Extensions;
	using Services.AuthService;

	public class BlogApiClient : ApiClientBase, IBlogApiClient
	{
		private readonly UserSession _userSession;

		public BlogApiClient(HttpClient httpClient, UserSession userSession) : base(httpClient)
		{
			_userSession = userSession;
		}

		public async Task<ApiResult<PostResponse>> GetPostAsync(string slug,
			CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage =
				CreateRequestMessage(HttpMethod.Get, $"api/v1/posts/{slug}", _userSession.AccessToken);
			return await SendAsync<PostResponse>(requestMessage, ct);
		}

		public async Task<GetPostsResponse> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null,
			CancellationToken ct = default)
		{
			string url = PreparePostsFetchingUrl("api/v1/posts", filterQuery, paginationQuery);
			HttpResponseMessage responseMessage =
				await HttpClient.GetWithBearerAsync(url, _userSession.AccessToken, ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception("Failed to get posts");
			}

			GetPostsResponse? getPostsResponse = await responseMessage.Content.ReadFromJsonAsync<GetPostsResponse>(ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public async Task<GetPostsResponse> GetOwnedPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default)
		{
			string url = PreparePostsFetchingUrl("api/v1/users/me/posts", filterQuery, paginationQuery);

			HttpResponseMessage responseMessage =
				await HttpClient.GetWithBearerAsync(url, _userSession.AccessToken, ct);
			GetPostsResponse? getPostsResponse = await responseMessage.Content.ReadFromJsonAsync<GetPostsResponse>(ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the api.");
		}

		public async Task<TagResponse> CreateTagAsync(CreateTagRequest createTagRequest,
			CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await HttpClient.PostWithBearerAsJsonAsync("api/v1/tags",
					createTagRequest,
					_userSession.AccessToken,
					ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to create tag: {responseMessage}");
			}

			TagResponse? tagResponse = await responseMessage.Content.ReadFromJsonAsync<TagResponse>(ct);
			return tagResponse ?? throw new InvalidOperationException("Empty response from the api");
		}

		public async Task<TagResponse> UpdateTagAsync(string tagSlug,
			UpdateTagRequest updateTagRequest, CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await HttpClient.PutWithBearerAsJsonAsync($"api/v1/tags/{tagSlug}",
					updateTagRequest,
					_userSession.AccessToken,
					ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to update tag: {responseMessage}");
			}

			TagResponse? tagResponse = await responseMessage.Content.ReadFromJsonAsync<TagResponse>(ct);
			return tagResponse ?? throw new InvalidOperationException("Empty response from the api.");
		}

		public async Task DeleteTagAsync(string tagSlug, CancellationToken ct = default)
		{
			HttpResponseMessage responseMessage =
				await HttpClient.DeleteWithBearerAsync($"api/v1/tags/{tagSlug}", _userSession.AccessToken, ct);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to delete tag: {responseMessage}");
			}
		}

		public async Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default)
		{
			GetTagsResponse? getTagsResponse = await HttpClient.GetFromJsonAsync<GetTagsResponse>("api/v1/tags", ct);
			return getTagsResponse ?? throw new InvalidOperationException("Empty response from the API.");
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
	}
}