namespace BlogCms.Views
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Data;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Threading;
    using Controls.DualPane;
    using ViewModels;

    public enum PreviewUiState
    {
        Editor,
        EditorAndPreview,
        Preview
    }

    public partial class PostEditorView : UserControl, IView<PostEditorViewModel>
    {
        private readonly DispatcherTimer _bodyEditDebounceTimer;
        
        public PostEditorViewModel? ViewModel
        {
            get => DataContext as PostEditorViewModel;
        }

        public PostEditorView()
        {
            InitializeComponent();
            _bodyEditDebounceTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            _bodyEditDebounceTimer.Tick += OnMarkdownDebounceTick;
            Unloaded += OnUnloaded;
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            Unloaded -= OnUnloaded;
            _bodyEditDebounceTimer.Tick -= OnMarkdownDebounceTick;
            _bodyEditDebounceTimer.Stop();
        }

        private void OnMarkdownDebounceTick(object? sender, EventArgs e)
        {
            _bodyEditDebounceTimer.Stop();
            MarkdownPreview.Markdown = TextBoxPostBody.Text;
        }

        private void TextBoxPostBody_OnSelectionChanged(object sender, RoutedEventArgs e)
        {
            int row = TextBoxPostBody.GetLineIndexFromCharacterIndex(TextBoxPostBody.CaretIndex);
            int col = TextBoxPostBody.CaretIndex - TextBoxPostBody.GetCharacterIndexFromLineIndex(row);
            TextBlockCursorPosition.Text = $"Line {row + 1}, Char {col + 1}";
        }

        private void TextBoxPostBody_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            _bodyEditDebounceTimer.Stop();
            _bodyEditDebounceTimer.Start();
        }

        private void TextBoxPostBody_OnTargetUpdated(object? sender, DataTransferEventArgs e)
        {
            _bodyEditDebounceTimer.Stop();
            MarkdownPreview.Markdown = TextBoxPostBody.Text;
        }

        private void MarkdownPreview_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;
            if (VisualTreeHelper.GetParent((DependencyObject)sender) is UIElement parent)
            {
                parent.RaiseEvent(new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = MouseWheelEvent,
                    Source = sender
                });
            }
        }
    }
}