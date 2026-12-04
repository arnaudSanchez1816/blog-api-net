namespace BlogCms.Services.AuthService
{
	using System.Net.Http;
	using System.Net.Http.Json;
	using BlogApi;
	using global::BlogApi.Contracts.V1.Responses;
	using Installers;
	using Microsoft.Extensions.Logging;
	using Models;

	public class AuthService : IAuthService
	{
		private readonly IBlogApiClient _apiClient;
		private readonly ILogger<AuthService> _logger;
		private UserResponse? _loggedInUser;

		public AuthService(IBlogApiClient apiClient, ILogger<AuthService> logger)
		{
			_apiClient = apiClient;
			_logger = logger;
		}

		public bool IsLoggedIn => _loggedInUser != null;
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