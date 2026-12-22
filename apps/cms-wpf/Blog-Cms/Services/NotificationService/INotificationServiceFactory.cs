namespace BlogCms.Services.NotificationService
{
    using Wpf.Ui.Controls;

    public interface INotificationServiceFactory
    {
        INotificationService CreateSnackbarService(SnackbarPresenter presenter);
    }
}