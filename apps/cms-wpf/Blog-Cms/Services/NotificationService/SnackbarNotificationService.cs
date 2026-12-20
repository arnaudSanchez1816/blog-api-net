namespace BlogCms.Services.NotificationService
{
    using Wpf.Ui;
    using Wpf.Ui.Controls;

    public class SnackbarNotificationService : INotificationService
    {
        private static readonly TimeSpan DEFAULT_DURATION = TimeSpan.FromSeconds(3);

        private readonly ISnackbarService _snackbarService;

        public SnackbarNotificationService(ISnackbarService snackbarService)
        {
            _snackbarService = snackbarService;
        }

        public void ShowSuccess(string title, string message, TimeSpan? duration = null)
        {
            ShowSnackbar(title, message, ControlAppearance.Success, duration ?? DEFAULT_DURATION);
        }

        public void ShowWarning(string title, string message, TimeSpan? duration = null)
        {
            ShowSnackbar(title, message, ControlAppearance.Caution, duration ?? DEFAULT_DURATION);
        }

        public void ShowError(string title, string message, TimeSpan? duration = null)
        {
            ShowSnackbar(title, message, ControlAppearance.Danger, duration ?? DEFAULT_DURATION);
        }

        private void ShowSnackbar(string title, string message, ControlAppearance appearance, TimeSpan duration)
        {
            _snackbarService.Show(title, message, appearance, null, duration);
        }
    }
}