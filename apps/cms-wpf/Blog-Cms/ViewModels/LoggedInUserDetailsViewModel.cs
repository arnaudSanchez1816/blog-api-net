namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.Input;
    using Services.AuthService;

    public partial class LoggedInUserDetailsViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;

        public string Username { get; }

        public LoggedInUserDetailsViewModel(IAuthService authService, UserSession userSession)
        {
            _authService = authService;
            Username = userSession.Username;
        }

        [RelayCommand]
        private async Task Logout(CancellationToken ct)
        {
            await _authService.Logout(ct);
        }
    }
}