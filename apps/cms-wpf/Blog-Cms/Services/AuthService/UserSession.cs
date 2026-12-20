namespace BlogCms.Services.AuthService
{
    using BlogApi.Contracts.V1.Responses;

    public sealed record UserSession
    {
        public required UserResponse User { get; init; }
        public required string AccessToken { get; set; }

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