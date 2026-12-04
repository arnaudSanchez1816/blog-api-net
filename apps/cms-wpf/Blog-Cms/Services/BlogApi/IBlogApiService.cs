namespace BlogCms.Services.BlogApi
{
	using global::BlogApi.Contracts.V1.Responses;

	public interface IBlogApiService
	{
		public Task<PostResponse> GetPostAsync(string slug, CancellationToken ct = default);

		public Task<GetPostsResponse> GetPostsAsync(CancellationToken ct = default);

		public Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default);
	}
}