namespace BlogCms.Services.AuthService
{
	using global::BlogApi.Contracts.V1.Responses;

	public sealed record UserSession
	{
		public required UserResponse User { get; init; }
		public required string AccessToken { get; init; }

		public string Username
		{
			get => User.Name;
		}

		public string Email
		{
			get => User.Email;
		}
	}
}