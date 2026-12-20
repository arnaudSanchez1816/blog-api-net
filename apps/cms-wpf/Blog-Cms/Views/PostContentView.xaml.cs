namespace BlogCms.Views
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using ViewModels;

    public partial class PostContentView : UserControl, IView<PostContentViewModel>
    {
        public PostContentViewModel? ViewModel
        {
            get => DataContext as PostContentViewModel;
        }

        public PostContentView()
        {
            InitializeComponent();
        }

        private void MarkdownViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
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