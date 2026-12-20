namespace BlogCms.Services.NotificationService
{
    public interface INotificationService
    {
        public void ShowSuccess(string title, string message, TimeSpan? duration = null);

        public void ShowWarning(string title, string message, TimeSpan? duration = null);

        public void ShowError(string title, string message, TimeSpan? duration = null);
    }
}