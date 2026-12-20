namespace BlogCms.Services.DialogService
{
    using Wpf.Ui.Controls;

    public interface IDialogServiceFactory
    {
        IDialogService Create(ContentDialogHost contentDialogHost);
    }
}