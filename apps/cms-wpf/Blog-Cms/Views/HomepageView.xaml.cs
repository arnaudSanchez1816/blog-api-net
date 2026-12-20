namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class HomepageView : UserControl, IView<HomepageViewModel>
    {
        public HomepageViewModel? ViewModel
        {
            get => DataContext as HomepageViewModel;
        }

        public HomepageView()
        {
            InitializeComponent();
        }
    }
}