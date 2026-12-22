namespace BlogCms.Services.NotificationService
{
    using Wpf.Ui;
    using Wpf.Ui.Controls;

    public class NotificationServiceFactory : INotificationServiceFactory
    {
        public INotificationService CreateSnackbarService(SnackbarPresenter presenter)
        {
            SnackbarService snackbarService = new SnackbarService();
            snackbarService.SetSnackbarPresenter(presenter);
            return new SnackbarNotificationService(snackbarService);
        }
    }
}