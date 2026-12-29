namespace BlogCms.ViewModels
{
    using Factories;
    using PostList;
    using Services.Navigation;
    using Stores.Posts;

    public class PostListingViewModel : NavigationPageViewModel
    {
        public PostListViewModel Posts { get; }

        public override string Title
        {
            get => "All Posts";
        }

        public PostListingViewModel(IPostListViewModelFactory postListFactory,
            IPostStore postStore, INavigationService navigationService)
        {
            Posts = postListFactory.Create(postStore.GetPostsAsync,
                post => navigationService.NavigateTo<PostContentViewModel>(post.Slug));
        }

        public override void OnNavigatedTo()
        {
            Posts.LoadPosts();
        }

        public override void Dispose()
        {
            Posts.Dispose();
            base.Dispose();
        }
    }
}