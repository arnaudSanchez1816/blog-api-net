namespace BlogCms.Services.AuthService
{
	using System.Diagnostics.CodeAnalysis;
	using Http;

	public interface IAuthService
	{
		[MemberNotNullWhen(true, nameof(CurrentSession))]
		public bool IsLoggedIn { get; }

		UserSession? CurrentSession { get; }

		event Action<bool>? LoggedInStatusChanged;

		public Task<ApiResult> Login(string email, string password, CancellationToken ct = default);
		public Task<ApiResult> Logout(CancellationToken ct = default);
		public Task<ApiResult<string>> RefreshTokenAsync(string rejectedToken, CancellationToken ct = default);
	}
}