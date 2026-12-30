namespace BlogCms.ViewModels
{
    using BlogApi.Contracts.V1.Responses;
    using Factories;
    using PostList;
    using Services.Navigation;
    using Stores.Tags.Posts;

    public class PostListingViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        
        public PostListViewModel Posts { get; }

        public override string Title
        {
            get => "All Posts";
        }

        public PostListingViewModel(IPostListViewModelFactory postListFactory,
            IPostStore postStore, INavigationService navigationService)
        {
            _navigationService = navigationService;

            Posts = postListFactory.Create(postStore.GetPostsAsync,
                new PostListOptions
                {
                    ViewPostHandler = OpenPostHandler
                });
        }

        private void OpenPostHandler(PostSummaryResponse post)
        {
            _navigationService.NavigateTo<PostContentViewModel>(post.Slug);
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