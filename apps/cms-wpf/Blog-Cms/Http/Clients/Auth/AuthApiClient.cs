namespace BlogCms.Http.Clients
{
    using System.Net;
    using System.Net.Http;
    using BlogApi.Contracts.V1.Responses;
    using Microsoft.Extensions.Logging;
    using Models;
    using Stores.Tags.RefreshToken;

    public class AuthApiClient : ApiClientBase, IAuthApiClient
    {
        private const string REFRESH_TOKEN_COOKIE = "__Http-REFRESHTOKEN";

        private readonly ApiCookieContainer _cookieContainer;

        public AuthApiClient(HttpClient httpClient, ILogger<AuthApiClient> logger, ApiCookieContainer cookieContainer) :
            base(httpClient, logger)
        {
            _cookieContainer = cookieContainer;
        }

        public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage =
                CreateRequestMessage(HttpMethod.Post, "api/v1/auth/login", content: request);
            return SendAsync<LoginResponse>(requestMessage, ct);
        }

        public Task<ApiResult> LogoutAsync(CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/auth/logout");
            return SendAsync(requestMessage, ct);
        }

        public Task<ApiResult<GetAccessTokenResponse>> RefreshTokenAsync(CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/auth/token");
            return SendAsync<GetAccessTokenResponse>(requestMessage, ct);
        }

        public Task<ApiResult<UserResponse>> GetUserDetails(string accessToken, CancellationToken ct = default)
        {
            HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/users/me", accessToken);
            return SendAsync<UserResponse>(requestMessage, ct);
        }

        public RefreshTokenData? GetRefreshToken()
        {
            Uri authUri = new Uri(HttpClient.BaseAddress!, "api/v1/auth");
            Cookie? cookie = _cookieContainer.GetCookies(authUri)[REFRESH_TOKEN_COOKIE];
            return cookie != null ? new RefreshTokenData(cookie.Value, cookie.Expires) : null;
        }

        public void SetRefreshToken(RefreshTokenData refreshToken)
        {
            Uri authUri = new Uri(HttpClient.BaseAddress!, "api/v1/auth");
            _cookieContainer.Add(new Cookie(REFRESH_TOKEN_COOKIE,
                refreshToken.Value,
                "/api/v1/auth",
                authUri.Host)
            {
                Secure = true,
                HttpOnly = true,
                Expires = refreshToken.ExpiresAt
            });
        }
    }
}