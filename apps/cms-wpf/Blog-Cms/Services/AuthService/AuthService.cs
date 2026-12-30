namespace BlogCms.Services.AuthService
{
    using CommunityToolkit.Mvvm.Messaging;
    using BlogApi.Contracts.V1.Responses;
    using Http;
    using Http.Clients;
    using Microsoft.Extensions.Logging;
    using Models;
    using Stores.Tags.RefreshToken;

    public class AuthService : IAuthService
    {
        private readonly IAuthApiClient _apiClient;
        private readonly IRefreshTokenStore _refreshTokenStore;
        private readonly ILogger<AuthService> _logger;
        private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);

        public AuthService(ILogger<AuthService> logger, IAuthApiClient apiClient,
            IRefreshTokenStore refreshTokenStore)
        {
            _logger = logger;
            _apiClient = apiClient;
            _refreshTokenStore = refreshTokenStore;
        }

        public bool IsLoggedIn
        {
            get => CurrentSession != null;
        }

        public UserSession? CurrentSession { get; private set; }
        public event Action<UserSession>? SessionStarted;
        public event Action<SessionEndReason>? SessionEnded;

        public async Task<ApiResult> Login(string email, string password, CancellationToken ct = default)
        {
            LoginRequest loginRequest = new LoginRequest
            {
                Email = email,
                Password = password
            };
            ApiResult<LoginResponse> loginResult = await _apiClient.LoginAsync(loginRequest, ct);
            if (loginResult.IsSuccess == false)
            {
                return loginResult.Error;
            }

            LoginResponse loginResponse = loginResult.Value;
            RefreshTokenData? refreshToken = _apiClient.GetRefreshToken();
            if (refreshToken == null)
            {
                _logger.LogWarning("Refresh token from http client is null, session will not be saved.");
            }
            else
            {
                _refreshTokenStore.Save(refreshToken);
            }

            CurrentSession = new UserSession
            {
                User = loginResponse.User,
                AccessToken = loginResponse.AccessToken
            };
            SessionStarted?.Invoke(CurrentSession);
            return ApiResult.Success();
        }

        public async Task<ApiResult> Logout(CancellationToken ct = default)
        {
            ApiResult result = await _apiClient.LogoutAsync(ct);
            EndSession(SessionEndReason.Logout);
            return result;
        }

        public async Task<ApiResult<string>> RefreshTokenAsync(string rejectedToken, CancellationToken ct = default)
        {
            await _refreshLock.WaitAsync(ct);
            try
            {
                if (CurrentSession != null && CurrentSession.AccessToken != rejectedToken)
                {
                    // Token was already refresh, send the new one
                    return CurrentSession.AccessToken;
                }

                ApiResult<GetAccessTokenResponse> result = await _apiClient.RefreshTokenAsync(ct);
                if (result.IsSuccess == false)
                {
                    if (result.Error.Kind == ApiErrorKind.Unauthorized)
                    {
                        EndSession(SessionEndReason.Expired);
                        return new ApiError
                        {
                            Kind = ApiErrorKind.Unauthorized,
                            Message = "Session expired, login again to continue."
                        };
                    }

                    return result.Error;
                }

                // Refresh token are single use so we need to update the store refresh token with the new one
                RefreshTokenData? refreshToken = _apiClient.GetRefreshToken();
                if (refreshToken == null)
                {
                    _logger.LogWarning("Refresh token from http client is null, session will not be saved.");
                }
                else
                {
                    _refreshTokenStore.Save(refreshToken);
                }

                if (CurrentSession == null)
                {
                    _logger.LogDebug("CurrentSession access token cannot be updated since the session is null.");
                }
                else
                {
                    CurrentSession.AccessToken = result.Value.AccessToken;
                }

                return result.Value.AccessToken;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public async Task<SessionRestoreResult> TryRestoreSessionAsync(CancellationToken ct = default)
        {
            if (CurrentSession != null)
            {
                _logger.LogDebug("UserSession already exists.");
                return SessionRestoreResult.Restored;
            }

            // Load the refresh token in the store
            RefreshTokenData? refreshTokenData = _refreshTokenStore.Load();
            if (refreshTokenData == null)
            {
                return SessionRestoreResult.NoSession;
            }

            // Set the api http client refresh token cookie to the loaded store token
            _apiClient.SetRefreshToken(refreshTokenData);
            // Try to get a valid access token
            ApiResult<string> refreshResult = await RefreshTokenAsync(string.Empty, ct);
            if (refreshResult.IsSuccess == false)
            {
                if (refreshResult.Error.Kind == ApiErrorKind.Unauthorized)
                {
                    _refreshTokenStore.Clear();
                    return SessionRestoreResult.Expired;
                }

                return SessionRestoreResult.Failed;
            }

            // To have a valid session we also need the logged user details
            string accessToken = refreshResult.Value;
            ApiResult<UserResponse> getUserResult = await _apiClient.GetUserDetails(accessToken, ct);
            if (getUserResult.IsSuccess == false)
            {
                if (getUserResult.Error.Kind == ApiErrorKind.Unauthorized)
                {
                    _refreshTokenStore.Clear();
                    return SessionRestoreResult.Expired;
                }

                return SessionRestoreResult.Failed;
            }

            CurrentSession = new UserSession
            {
                AccessToken = accessToken,
                User = getUserResult.Value
            };
            SessionStarted?.Invoke(CurrentSession);

            return SessionRestoreResult.Restored;
        }

        private void EndSession(SessionEndReason reason)
        {
            CurrentSession = null;
            SessionEnded?.Invoke(reason);
            _refreshTokenStore.Clear();
        }
    }
}