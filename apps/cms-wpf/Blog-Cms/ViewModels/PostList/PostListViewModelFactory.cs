namespace BlogCms.ViewModels.PostList
{
    using Factories;
    using Factory;

    public class PostListViewModelFactory : IPostListViewModelFactory
    {
        private readonly IViewModelFactory _viewModelFactory;

        public PostListViewModelFactory(IViewModelFactory viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        public PostListViewModel Create(FetchPostsDelegate fetchPostsDelegate,
            OpenPostDelegate openPostDelegate, PostListOptions? options = null)
        {
            return _viewModelFactory.Create<PostListViewModel>(fetchPostsDelegate,
                openPostDelegate,
                options ?? new PostListOptions());
        }
    }
}