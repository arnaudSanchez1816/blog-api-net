namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class PostListingView : UserControl, IView<PostListingViewModel>
    {
        public PostListingViewModel? ViewModel
        {
            get => DataContext as PostListingViewModel;
        }

        public PostListingView()
        {
            InitializeComponent();
        }
    }
}