namespace BlogCms.Services.DialogService
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Data;
    using ViewModels.Dialogs;
    using Wpf.Ui;
    using Wpf.Ui.Controls;
    using TextBlock = Wpf.Ui.Controls.TextBlock;

    public class DialogService : IDialogService
    {
        private const double DEFAULT_DIALOG_WIDTH = 450;
        private readonly IContentDialogService _contentDialogService;

        public DialogService(IContentDialogService contentDialogService)
        {
            _contentDialogService = contentDialogService;
        }

        public async Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "OK",
            string cancelText = "Cancel",
            CancellationToken ct = default)
        {
            ContentDialog dialog = CreateDialog(title,
                new TextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap // To avoid message length override the dialog width
                },
                confirmText,
                cancelText);
            ContentDialogResult result = await _contentDialogService.ShowAsync(dialog, ct);
            return result == ContentDialogResult.Primary;
        }

        public async Task<bool> ShowFormAsync(IDialogViewModel dialogViewModel, CancellationToken ct = default)
        {
            ContentDialog contentDialog =
                CreateDialog(dialogViewModel.Title, dialogViewModel, dialogViewModel.ConfirmText);
            ScrollViewer.SetVerticalScrollBarVisibility(contentDialog, ScrollBarVisibility.Disabled);
            contentDialog.SetBinding(ContentDialog.IsPrimaryButtonEnabledProperty,
                new Binding(nameof(IDialogViewModel.CanConfirm))
                {
                    Source = dialogViewModel
                });
            ContentDialogResult result = await _contentDialogService.ShowAsync(contentDialog, ct);
            return result == ContentDialogResult.Primary;
        }

        private static ContentDialog CreateDialog(string title, object content, string primaryText,
            string closeText = "Cancel")
        {
            return new ContentDialog
            {
                Title = title,
                Content = new ContentControl
                {
                    Content = content,
                    MinWidth = DEFAULT_DIALOG_WIDTH
                },
                PrimaryButtonText = primaryText,
                CloseButtonText = closeText
            };
        }
    }
}