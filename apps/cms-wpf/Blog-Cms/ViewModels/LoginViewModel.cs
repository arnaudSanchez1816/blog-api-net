namespace BlogCms.ViewModels
{
    using System.ComponentModel.DataAnnotations;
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

        // Validate email in submit to avoid annoying invalid email when typing
        [ObservableProperty]
        [Required(ErrorMessage = "Enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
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

        // Only validate on submit, and hide the error as soon as the user starts fixing it
        partial void OnEmailChanged(string? value)
        {
            ClearErrors(nameof(Email));
        }

        // PasswordBox is passed as a parameter as reference as one way to get the password value if using built int PasswordBox control in other projects.
        [RelayCommand]
        private async Task Login(PasswordBox passwordBox, CancellationToken ct)
        {
            ErrorMessage = null;
            try
            {
                ValidateAllProperties();
                if (string.IsNullOrEmpty(passwordBox.Password))
                {
                    ErrorMessage = "Enter your password.";
                }

                if (HasErrors || ErrorMessage != null)
                {
                    return;
                }

                ApiResult result = await _authService.Login(Email!, passwordBox.Password, ct);
                if (result.IsSuccess == false)
                {
                    ApiError error = result.Error;
                    ErrorMessage = error.Kind switch
                    {
                        // The API validation messages are written for developers, don't show them to the user
                        ApiErrorKind.BadRequest when error.ValidationErrors is { Count: > 0 }
                            => "Check your email and password, then try again.",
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