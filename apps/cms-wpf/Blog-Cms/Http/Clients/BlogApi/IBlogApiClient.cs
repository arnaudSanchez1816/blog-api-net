namespace BlogCms.Http.Clients
{
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;

	public interface IBlogApiClient
	{
		public Task<ApiResult<PostResponse>> GetPostAsync(string slug, string accessToken,
			CancellationToken ct = default);

		public Task<GetPostsResponse> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default);

		public Task<GetPostsResponse> GetPostsAsync(string accessToken, GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default);

		public Task<GetPostsResponse> GetOwnedPostsAsync(string accessToken, GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default);

		public Task<TagResponse> CreateTagAsync(string accessToken, CreateTagRequest createTagRequest,
			CancellationToken ct = default);

		public Task<TagResponse> UpdateTagAsync(string accessToken, string tagSlug, UpdateTagRequest updateTagRequest,
			CancellationToken ct = default);

		public Task DeleteTagAsync(string accessToken, string tagSlug, CancellationToken ct = default);

		public Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default);
	}
}