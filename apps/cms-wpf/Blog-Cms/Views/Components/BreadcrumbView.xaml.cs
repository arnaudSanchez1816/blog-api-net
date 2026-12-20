namespace BlogCms.Views.Components
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class BreadcrumbView : UserControl, IView<BreadcrumbViewModel>
    {
        public BreadcrumbViewModel? ViewModel
        {
            get => DataContext as BreadcrumbViewModel;
        }

        public BreadcrumbView()
        {
            InitializeComponent();
        }
    }
}