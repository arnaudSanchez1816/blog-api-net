namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Http;
    using Services.AuthService;
    using Services.Navigation;
    using Services.NotificationService;
    using Wpf.Ui.Controls;

    public partial class LoginViewModel : ViewModelBase, IPageViewModel
    {
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;

        [ObservableProperty]
        public partial string? Email { get; set; }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public string Title
        {
            get => "Login";
        }

        public LoginViewModel(IAuthService authService, INotificationService notificationService,
            LoginReason? loginReason = null)
        {
            _authService = authService;
            _notificationService = notificationService;
            if (loginReason is { } reason)
            {
                NotifySessionEnded(reason);
            }
        }

        // PasswordBox is passed as a parameter as reference as one way to get the password value if using built int PasswordBox control in other projects.
        [RelayCommand]
        private async Task Login(PasswordBox passwordBox, CancellationToken ct)
        {
            ErrorMessage = null;
            try
            {
                if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(passwordBox.Password))
                {
                    ErrorMessage = "Email and Password are required.";
                    return;
                }

                ApiResult result = await _authService.Login(Email, passwordBox.Password, ct);
                if (result.IsSuccess == false)
                {
                    ApiError error = result.Error;
                    ErrorMessage = error.Kind switch
                    {
                        ApiErrorKind.BadRequest when error.ValidationErrors is { Count: > 0 } validationErrors
                            => string.Join("\n", validationErrors.Values.SelectMany(m => m)),
                        ApiErrorKind.BadRequest => error.Message ?? "Invalid email or password.",
                        ApiErrorKind.TooManyRequests => error.RetryAfter is { } wait
                            ? $"Too many attempts. Try again in {wait.TotalSeconds:0} seconds."
                            : "Too many attempts. Please try again later.",
                        ApiErrorKind.Network => "Can't reach the server. Check your connection.",
                        ApiErrorKind.Timeout => "Server took too long to respond.",
                        ApiErrorKind.ServerError => "Server error.",
                        _ => "Login failed for unexpected reason."
                    };
                }
            }
            catch (OperationCanceledException)
            {
                // Operation canceled
            }
        }

        private void NotifySessionEnded(LoginReason reason)
        {
            switch (reason)
            {
                case LoginReason.Logout:
                    _notificationService.ShowSuccess("Logged out",
                        "You have successfully logged out.",
                        TimeSpan.FromSeconds(2));
                    break;
                case LoginReason.SessionExpired:
                    // _notificationService.ShowWarning("Session expired",
                    // 	"Your session has expired, please login again.",
                    // 	TimeSpan.FromSeconds(5));
                    ErrorMessage = "Your session has expired, please log in again.";
                    break;
                case LoginReason.SessionRestoreFailed:
                    // _notificationService.ShowWarning("Authentication error",
                    // 	"Failed to restore session, please log in again.",
                    // 	TimeSpan.FromSeconds(5));
                    ErrorMessage = "Failed to restore session, please log in again.";
                    break;
                default:
                    ErrorMessage = null;
                    break;
            }
        }

        public enum LoginReason
        {
            NoSession,
            Logout,
            SessionExpired,
            SessionRestoreFailed
        }
    }
}