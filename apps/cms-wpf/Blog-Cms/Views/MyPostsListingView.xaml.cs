namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class MyPostsListingView : UserControl, IView<MyPostsListingViewModel>
    {
        public MyPostsListingViewModel? ViewModel
        {
            get => DataContext as MyPostsListingViewModel;
        }

        public MyPostsListingView()
        {
            InitializeComponent();
        }
    }
}