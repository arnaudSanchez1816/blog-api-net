namespace BlogCms.Http.Clients
{
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;

	public interface IBlogApiClient
	{
		public Task<ApiResult<PostResponse>> GetPostAsync(string slug, CancellationToken ct = default);

		public Task<GetPostsResponse> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default);

		public Task<GetPostsResponse> GetOwnedPostsAsync(GetPostsFilterQuery? filterQuery = null,
			PaginationQuery? paginationQuery = null, CancellationToken ct = default);

		public Task<TagResponse> CreateTagAsync(CreateTagRequest createTagRequest,
			CancellationToken ct = default);

		public Task<TagResponse> UpdateTagAsync(string tagSlug, UpdateTagRequest updateTagRequest,
			CancellationToken ct = default);

		public Task DeleteTagAsync(string tagSlug, CancellationToken ct = default);

		public Task<GetTagsResponse> GetTagsAsync(CancellationToken ct = default);
	}
}