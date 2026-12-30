namespace BlogCms.Stores.Tags.Posts
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Requests.Queries;
    using BlogApi.Contracts.V1.Responses;
    using Http;

    public interface IPostStore
    {
        Task<ApiResult<GetPostsResponse>> GetPostsAsync(GetPostsFilterQuery? filter = null,
            PaginationQuery? pagination = null, CancellationToken ct = default);

        Task<ApiResult<GetPostsResponse>> GetMyPostsAsync(GetPostsFilterQuery? filter = null,
            PaginationQuery? pagination = null, CancellationToken ct = default);

        Task<ApiResult<PostResponse>> GetPostAsync(Guid id, CancellationToken ct = default);
        Task<ApiResult<PostResponse>> GetPostAsync(string slug, CancellationToken ct = default);

        Task<ApiResult<PostResponse>> CreateAsync(CreatePostRequest request, CancellationToken ct = default);

        Task<ApiResult<PostResponse>> UpdateAsync(string slug, UpdatePostRequest request,
            CancellationToken ct = default);

        Task<ApiResult<PostResponse>> DeleteAsync(string slug, CancellationToken ct = default);
    }
}