namespace BlogCms.Services.DialogService
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Threading;
    using ViewModels.Dialogs;
    using Wpf.Ui;
    using Wpf.Ui.Controls;
    using MessageBox = Wpf.Ui.Controls.MessageBox;
    using MessageBoxResult = Wpf.Ui.Controls.MessageBoxResult;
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

        public async Task<bool> ShowModalConfirmAsync(string title, string message, string confirmText = "OK",
            string cancelText = "Cancel",
            CancellationToken ct = default)
        {
            // Let the Closing event finish first, a window can't own another one while it is closing
            await Dispatcher.Yield();

            MessageBox messageBox = new MessageBox
            {
                Title = title,
                Content = new TextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = confirmText,
                CloseButtonText = cancelText,
                Owner = Window.GetWindow(_contentDialogService.GetDialogHostEx()!),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            MessageBoxResult result = await messageBox.ShowDialogAsync(true, ct);
            return result == MessageBoxResult.Primary;
        }

        public async Task<bool> ShowFormAsync(IDialogViewModel dialogViewModel, CancellationToken ct = default)
        {
            ContentDialog contentDialog =
                CreateDialog(dialogViewModel.Title, dialogViewModel, dialogViewModel.ConfirmText);
            ScrollViewer.SetVerticalScrollBarVisibility(contentDialog, ScrollBarVisibility.Disabled);
            // Not done with IsPrimaryButtonEnabled: WPF UI hides the button instead of graying it out
            contentDialog.Closing += (_, args) =>
            {
                if (args.Result == ContentDialogResult.Primary && !dialogViewModel.CanConfirm)
                {
                    args.Cancel = true;
                }
            };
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