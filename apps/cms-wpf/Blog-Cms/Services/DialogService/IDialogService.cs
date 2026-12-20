namespace BlogCms.Services.DialogService
{
    using ViewModels.Dialogs;

    public interface IDialogService
    {
        Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "OK",
            string cancelText = "Cancel", CancellationToken ct = default);

        Task<bool> ShowFormAsync(IDialogViewModel dialogViewModel, CancellationToken ct = default);
    }
}