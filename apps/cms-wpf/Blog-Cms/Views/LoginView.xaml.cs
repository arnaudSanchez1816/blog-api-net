namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class LoginView : UserControl, IView<LoginViewModel>
    {
        public LoginViewModel? ViewModel
        {
            get => DataContext as LoginViewModel;
        }

        public LoginView()
        {
            InitializeComponent();
        }
    }
}