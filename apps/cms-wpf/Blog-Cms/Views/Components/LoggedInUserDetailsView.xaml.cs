namespace BlogCms.Views.Components
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class LoggedInUserDetailsView : UserControl, IView<LoggedInUserDetailsViewModel>
    {
        public LoggedInUserDetailsViewModel? ViewModel
        {
            get => DataContext as LoggedInUserDetailsViewModel;
        }

        public LoggedInUserDetailsView()
        {
            InitializeComponent();
        }
    }
}