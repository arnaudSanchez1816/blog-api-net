namespace BlogCms.Services.AuthService
{
	using System.Diagnostics.CodeAnalysis;

	public interface IAuthService
	{
		[MemberNotNullWhen(true, nameof(CurrentSession))]
		public bool IsLoggedIn { get; }

		UserSession? CurrentSession { get; }

		event Action<bool>? LoggedInStatusChanged;

		public Task Login(string email, string password, CancellationToken ct = default);
		public Task Logout(CancellationToken ct = default);
	}
}