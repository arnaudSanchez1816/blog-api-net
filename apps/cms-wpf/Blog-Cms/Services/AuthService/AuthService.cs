namespace BlogCms.Services.AuthService
{
	using BlogApi;
	using global::BlogApi.Contracts.V1.Responses;
	using Microsoft.Extensions.Logging;
	using Models;

	public class AuthService : IAuthService
	{
		private readonly IBlogApiClient _apiClient;
		private readonly ILogger<AuthService> _logger;

		public AuthService(IBlogApiClient apiClient, ILogger<AuthService> logger)
		{
			_apiClient = apiClient;
			_logger = logger;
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
			CurrentSession = null;
			LoggedInStatusChanged?.Invoke(IsLoggedIn);
			return result;
		}
	}
}