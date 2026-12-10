namespace BlogCms.Services.BlogApi
{
	using global::BlogApi.Contracts.V1.Requests;
	using global::BlogApi.Contracts.V1.Requests.Queries;
	using global::BlogApi.Contracts.V1.Responses;
	using Models;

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

		public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);

		public Task<ApiResult> LogoutAsync(CancellationToken ct = default);
	}
}