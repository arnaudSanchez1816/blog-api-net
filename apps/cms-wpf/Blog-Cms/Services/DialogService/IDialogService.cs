namespace BlogCms.Services.DialogService
{
    using ViewModels.Dialogs;

    public interface IDialogService
    {
        Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "OK",
            string cancelText = "Cancel", CancellationToken ct = default);

        /// <summary>
        /// Same as <see cref="ShowConfirmAsync"/>, but in its own window which blocks the rest of the app.
        /// </summary>
        Task<bool> ShowModalConfirmAsync(string title, string message, string confirmText = "OK",
            string cancelText = "Cancel", CancellationToken ct = default);

        Task<bool> ShowFormAsync(IDialogViewModel dialogViewModel, CancellationToken ct = default);
    }
}