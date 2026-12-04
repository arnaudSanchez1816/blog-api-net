namespace BlogCms.Services.BlogApi
{
	using System.Net.Http;
	using System.Net.Http.Json;
	using global::BlogApi.Contracts.V1.Responses;

	public class BlogApiService : IBlogApiService
	{
		private readonly HttpClient _httpClient;

		public BlogApiService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<PostResponse> GetPostAsync(string slug, CancellationToken ct = default)
		{
			PostResponse? response = await _httpClient.GetFromJsonAsync<PostResponse>($"api/v1/posts/{slug}", ct);
			return response ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public async Task<GetPostsResponse> GetPostsAsync(CancellationToken ct = default)
		{
			GetPostsResponse? getPostsResponse =
				await _httpClient.GetFromJsonAsync<GetPostsResponse>("api/v1/posts", ct);
			return getPostsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}

		public async Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default)
		{
			GetTagsResponse? getTagsResponse = await _httpClient.GetFromJsonAsync<GetTagsResponse>("api/v1/tags", ct);
			return getTagsResponse ?? throw new InvalidOperationException("Empty response from the API.");
		}
	}
}