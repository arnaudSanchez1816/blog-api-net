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

		public async Task Login(string email, string password, CancellationToken ct = default)
		{
			LoginRequest loginRequest = new LoginRequest
			{
				Email = email,
				Password = password
			};
			LoginResponse loginResponse = await _apiClient.LoginAsync(loginRequest, ct);
			CurrentSession = new UserSession
			{
				User = loginResponse.User,
				AccessToken = loginResponse.AccessToken
			};
			LoggedInStatusChanged?.Invoke(IsLoggedIn);
		}

		public Task Logout(CancellationToken ct = default)
		{
			throw new NotImplementedException();
		}
	}
}