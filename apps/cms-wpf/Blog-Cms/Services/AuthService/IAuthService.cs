namespace BlogCms.Services.AuthService
{
	public interface IAuthService
	{
		public bool IsLoggedIn { get; }
		
		event Action<bool>? LoggedInStatusChanged; 

		public Task Login(string email, string password, CancellationToken ct = default);
		public Task Logout(CancellationToken ct = default);
	}
}