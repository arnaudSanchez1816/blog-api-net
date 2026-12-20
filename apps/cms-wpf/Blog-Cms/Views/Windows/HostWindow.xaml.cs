namespace BlogCms.Views.Windows
{
    using System.ComponentModel;
    using System.Windows;
    using System.Windows.Input;
    using ViewModels;

    public partial class HostWindow : Window, IView<WindowViewModel>
    {
        public WindowViewModel? ViewModel
        {
            get => DataContext as WindowViewModel;
        }

        public HostWindow()
        {
            InitializeComponent();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (e.Cancel == false)
            {
                Owner?.Activate();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (ViewModel != null)
            {
                ViewModel.Dispose();
            }

            base.OnClosed(e);
        }

        private void OnCloseExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }
    }
}