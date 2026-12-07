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
		private UserResponse? _loggedInUser;
		private string? _currentAccessToken;

		public AuthService(IBlogApiClient apiClient, ILogger<AuthService> logger)
		{
			_apiClient = apiClient;
			_logger = logger;
		}

		public bool IsLoggedIn
		{
			get => _loggedInUser != null;
		}

		public string? AccessToken
		{
			get => _currentAccessToken;
		}

		public event Action<bool>? LoggedInStatusChanged;

		public async Task Login(string email, string password, CancellationToken ct = default)
		{
			try
			{
				LoginRequest loginRequest = new LoginRequest
				{
					Email = email,
					Password = password
				};
				LoginResponse loginResponse = await _apiClient.LoginAsync(loginRequest, ct);
				_loggedInUser = loginResponse.User;
				_currentAccessToken = loginResponse.AccessToken;
				LoggedInStatusChanged?.Invoke(IsLoggedIn);
			}
			catch (Exception e)
			{
				_logger.LogError(e, "Failed to login: {EMessage}", e.Message);
			}
		}

		public Task Logout(CancellationToken ct = default)
		{
			throw new NotImplementedException();
		}
	}
}