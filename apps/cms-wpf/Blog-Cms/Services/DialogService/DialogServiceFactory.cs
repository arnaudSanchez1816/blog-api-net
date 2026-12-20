namespace BlogCms.Services.DialogService
{
    using Wpf.Ui;
    using Wpf.Ui.Controls;

    public class DialogServiceFactory : IDialogServiceFactory
    {
        public IDialogService Create(ContentDialogHost contentDialogHost)
        {
            ContentDialogService contentDialogService = new ContentDialogService();
            contentDialogService.SetDialogHost(contentDialogHost);
            return new DialogService(contentDialogService);
        }
    }
}