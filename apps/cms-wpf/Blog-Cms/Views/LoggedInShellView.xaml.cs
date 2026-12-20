namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class LoggedInShellView : UserControl, IView<LoggedInShellViewModel>
    {
        public LoggedInShellViewModel? ViewModel
        {
            get => DataContext as LoggedInShellViewModel;
        }

        public LoggedInShellView()
        {
            InitializeComponent();
        }
    }
}