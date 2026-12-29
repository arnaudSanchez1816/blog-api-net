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

        public PostListViewModel Create(FetchPostsDelegate fetchPostsDelegate, PostListOptions? options = null)
        {
            return _viewModelFactory.Create<PostListViewModel>(fetchPostsDelegate,
                options ?? new PostListOptions());
        }
    }
}