namespace BlogCms.Views.Components
{
    using System.Windows.Controls;
    using ViewModels.PostList;

    public partial class PostListView : UserControl, IView<PostListViewModel>
    {
        public PostListViewModel? ViewModel
        {
            get => DataContext as PostListViewModel;
        }

        public PostListView()
        {
            InitializeComponent();
        }
    }
}