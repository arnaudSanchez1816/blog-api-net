namespace BlogCms.Services.BlogApi
{
	using global::BlogApi.Contracts.V1.Responses;
	using Models;

	public interface IBlogApiClient
	{
		public Task<PostResponse> GetPostAsync(string slug, CancellationToken ct = default);

		public Task<GetPostsResponse> GetPostsAsync(CancellationToken ct = default);

		public Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default);
		
		public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
	}
}