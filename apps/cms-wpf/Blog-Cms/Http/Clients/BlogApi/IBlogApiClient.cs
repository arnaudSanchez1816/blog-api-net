namespace BlogCms.Http.Clients
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Requests.Queries;
    using BlogApi.Contracts.V1.Responses;

    public interface IBlogApiClient
    {
        public Task<ApiResult<PostResponse>> GetPostAsync(Guid id, CancellationToken ct = default);
        public Task<ApiResult<PostResponse>> GetPostAsync(string slug, CancellationToken ct = default);

        public Task<ApiResult<GetPostsResponse>> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
            PaginationQuery? paginationQuery = null, CancellationToken ct = default);

        public Task<ApiResult<GetPostsResponse>> GetOwnedPostsAsync(GetPostsFilterQuery? filterQuery = null,
            PaginationQuery? paginationQuery = null, CancellationToken ct = default);

        public Task<ApiResult<PostResponse>> CreatePostAsync(CreatePostRequest request, CancellationToken ct = default);

        public Task<ApiResult<PostResponse>> UpdatePostAsync(string slug, UpdatePostRequest request,
            CancellationToken ct = default);

        public Task<ApiResult<PostResponse>> DeletePostAsync(string slug, CancellationToken ct = default);

        public Task<ApiResult<TagResponse>> CreateTagAsync(CreateTagRequest createTagRequest,
            CancellationToken ct = default);

        public Task<ApiResult<TagResponse>> UpdateTagAsync(string tagSlug, UpdateTagRequest updateTagRequest,
            CancellationToken ct = default);

        public Task<ApiResult> DeleteTagAsync(string tagSlug, CancellationToken ct = default);

        public Task<ApiResult<GetTagsResponse>> GetTagsAsync(CancellationToken ct = default);
    }
}