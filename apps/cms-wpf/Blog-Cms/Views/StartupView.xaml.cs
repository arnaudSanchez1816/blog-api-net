namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class StartupView : UserControl, IView<StartupViewModel>
    {
        public StartupViewModel? ViewModel
        {
            get => DataContext as StartupViewModel;
        }

        public StartupView()
        {
            InitializeComponent();
        }
    }
}