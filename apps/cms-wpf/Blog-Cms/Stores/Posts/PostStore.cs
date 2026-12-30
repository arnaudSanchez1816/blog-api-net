namespace BlogCms.Stores.Tags.Posts
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Requests.Queries;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.Messaging;
    using Http;
    using Http.Clients;
    using Messages.Messengers;
    using Messages.Posts;

    public class PostStore : IPostStore
    {
        private readonly IBlogApiClient _apiClient;
        private readonly IUserSessionMessenger _messenger;

        public PostStore(IBlogApiClient apiClient, IUserSessionMessenger messenger)
        {
            _apiClient = apiClient;
            _messenger = messenger;
        }

        public async Task<ApiResult<GetPostsResponse>> GetPostsAsync(GetPostsFilterQuery? filter = null,
            PaginationQuery? pagination = null, CancellationToken ct = default)
        {
            ApiResult<GetPostsResponse> result = await _apiClient.GetPostsAsync(filter, pagination, ct);
            return result;
        }

        public async Task<ApiResult<GetPostsResponse>> GetMyPostsAsync(GetPostsFilterQuery? filter = null,
            PaginationQuery? pagination = null, CancellationToken ct = default)
        {
            return await _apiClient.GetOwnedPostsAsync(filter, pagination, ct);
        }

        public async Task<ApiResult<PostResponse>> GetPostAsync(Guid id, CancellationToken ct = default)
        {
            return await _apiClient.GetPostAsync(id, ct);
        }

        public async Task<ApiResult<PostResponse>> GetPostAsync(string slug, CancellationToken ct = default)
        {
            return await _apiClient.GetPostAsync(slug, ct);
        }

        public async Task<ApiResult<PostResponse>> CreateAsync(CreatePostRequest request,
            CancellationToken ct = default)
        {
            ApiResult<PostResponse> result = await _apiClient.CreatePostAsync(request, ct);
            if (result.IsSuccess)
            {
                _messenger.Send(new PostCreatedMessage(result.Value));
            }

            return result;
        }

        public async Task<ApiResult<PostResponse>> UpdateAsync(string slug, UpdatePostRequest request,
            CancellationToken ct = default)
        {
            ApiResult<PostResponse> result = await _apiClient.UpdatePostAsync(slug, request, ct);
            if (result.IsSuccess)
            {
                _messenger.Send(new PostUpdatedMessage(result.Value));
            }

            return result;
        }

        public async Task<ApiResult<PostResponse>> DeleteAsync(string slug, CancellationToken ct = default)
        {
            ApiResult<PostResponse> result = await _apiClient.DeletePostAsync(slug, ct);
            if (result.IsSuccess)
            {
                _messenger.Send(new PostDeletedMessage(result.Value));
            }

            return result;
        }
    }
}