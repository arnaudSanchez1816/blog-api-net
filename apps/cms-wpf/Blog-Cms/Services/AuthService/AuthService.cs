namespace BlogCms.Services.AuthService
{
	using CommunityToolkit.Mvvm.Messaging;
	using BlogApi.Contracts.V1.Responses;
	using Http;
	using Http.Clients;
	using Messages.Auth;
	using Microsoft.Extensions.Logging;
	using Models;

	public class AuthService : IAuthService
	{
		private readonly IAuthApiClient _apiClient;
		private readonly ILogger<AuthService> _logger;
		private readonly IMessenger _messenger;
		private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);

		public AuthService(ILogger<AuthService> logger, IAuthApiClient apiClient, IMessenger messenger)
		{
			_logger = logger;
			_apiClient = apiClient;
			_messenger = messenger;
		}

		public bool IsLoggedIn
		{
			get => CurrentSession != null;
		}

		public UserSession? CurrentSession { get; private set; }
		public event Action<bool>? LoggedInStatusChanged;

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
			CurrentSession = new UserSession
			{
				User = loginResponse.User,
				AccessToken = loginResponse.AccessToken
			};
			LoggedInStatusChanged?.Invoke(IsLoggedIn);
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
					EndSession(SessionEndReason.Expired);
					return new ApiError
					{
						Kind = ApiErrorKind.Unauthorized,
						Message = "Session expired, login again to continue."
					};
				}

				CurrentSession!.AccessToken = result.Value.AccessToken;

				return result.Value.AccessToken;
			}
			finally
			{
				_refreshLock.Release();
			}
		}

		private void EndSession(SessionEndReason reason)
		{
			CurrentSession = null;
			LoggedInStatusChanged?.Invoke(IsLoggedIn);
			_messenger.Send(new SessionEndedMessage(reason));
		}
	}
}