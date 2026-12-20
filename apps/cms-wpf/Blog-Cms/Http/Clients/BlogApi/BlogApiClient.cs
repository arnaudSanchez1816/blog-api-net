namespace BlogCms.Http.Clients
{
    using System.Collections.Specialized;
    using System.Net.Http;
    using System.Web;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Requests.Queries;
    using BlogApi.Contracts.V1.Responses;
    using Microsoft.Extensions.Logging;
    using Services.AuthService;

    public class BlogApiClient : ApiClientBase, IBlogApiClient
    {
        private readonly UserSession _userSession;

        public BlogApiClient(HttpClient httpClient, UserSession userSession, ILogger<BlogApiClient> logger) : base(
            httpClient,
            logger)
        {
            _userSession = userSession;
        }

        #region Posts
        public async Task<ApiResult<PostResponse>> GetPostAsync(Guid id,
            CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Get, $"api/v1/posts/id/{id}", _userSession.AccessToken);
            return await SendAsync<PostResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<PostResponse>> GetPostAsync(string slug,
            CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Get, $"api/v1/posts/{slug}", _userSession.AccessToken);
            return await SendAsync<PostResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<GetPostsResponse>> GetPostsAsync(GetPostsFilterQuery? filterQuery = null,
            PaginationQuery? paginationQuery = null,
            CancellationToken ct = default)
        {
            string url = PreparePostsFetchingUrl("api/v1/posts", filterQuery, paginationQuery);
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, url, _userSession.AccessToken);
            return await SendAsync<GetPostsResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<GetPostsResponse>> GetOwnedPostsAsync(GetPostsFilterQuery? filterQuery = null,
            PaginationQuery? paginationQuery = null, CancellationToken ct = default)
        {
            string url = PreparePostsFetchingUrl("api/v1/users/me/posts", filterQuery, paginationQuery);
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, url, _userSession.AccessToken);
            return await SendAsync<GetPostsResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<PostResponse>> CreatePostAsync(CreatePostRequest request,
            CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Post, "api/v1/posts", _userSession.AccessToken, request);
            return await SendAsync<PostResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<PostResponse>> UpdatePostAsync(string slug, UpdatePostRequest request,
            CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Put,
                $"api/v1/posts/{slug}",
                _userSession.AccessToken,
                request);
            return await SendAsync<PostResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<PostResponse>> DeletePostAsync(string slug, CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Delete, $"api/v1/posts/{slug}", _userSession.AccessToken);
            return await SendAsync<PostResponse>(requestMessage, ct);
        }
        #endregion

        #region Tags
        public async Task<ApiResult<TagResponse>> CreateTagAsync(CreateTagRequest createTagRequest,
            CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Post,
                "api/v1/tags",
                _userSession.AccessToken,
                createTagRequest);
            return await SendAsync<TagResponse>(requestMessage, ct);
        }

        public async Task<ApiResult<TagResponse>> UpdateTagAsync(string tagSlug,
            UpdateTagRequest updateTagRequest, CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Put,
                $"api/v1/tags/{tagSlug}",
                _userSession.AccessToken,
                updateTagRequest);
            return await SendAsync<TagResponse>(requestMessage, ct);
        }

        public async Task<ApiResult> DeleteTagAsync(string tagSlug, CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Delete, $"api/v1/tags/{tagSlug}", _userSession.AccessToken);
            return await SendAsync(requestMessage, ct);
        }

        public async Task<ApiResult<GetTagsResponse>> GetTagsAsync(CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Get, "api/v1/tags", _userSession.AccessToken);
            return await SendAsync<GetTagsResponse>(requestMessage, ct);
        }
        #endregion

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