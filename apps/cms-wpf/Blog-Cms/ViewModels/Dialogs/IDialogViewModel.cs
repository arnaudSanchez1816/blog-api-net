namespace BlogCms.ViewModels.Dialogs
{
    public interface IDialogViewModel
    {
        string Title { get; }
        string ConfirmText { get; }
        bool CanConfirm { get; }
    }
}