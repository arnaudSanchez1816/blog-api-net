namespace BlogCms.ViewModels
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.Input;
    using Factories;
    using Microsoft.Extensions.Logging;
    using PostList;
    using Services.AuthService;
    using Services.Navigation;
    using Stores.Tags.Posts;

    public partial class HomepageViewModel : NavigationPageViewModel
    {
        private readonly ILogger<HomepageViewModel> _logger;
        private readonly INavigationService _navigationService;
        private readonly UserSession _userSession;

        public PostListViewModel RecentPosts { get; }

        public string Username
        {
            get => _userSession.Username;
        }

        public override string Title
        {
            get => "Home";
        }

        public HomepageViewModel(INavigationService navigationService, IPostStore postStore,
            ILogger<HomepageViewModel> logger, UserSession userSession, IPostListViewModelFactory postListFactory)
        {
            _navigationService = navigationService;
            _logger = logger;
            _userSession = userSession;
            RecentPosts = postListFactory.Create(postStore.GetPostsAsync,
                new PostListOptions
                {
                    PageSize = 5,
                    SortBy = PostSortOption.PublishedAtDescending,
                    ViewPostHandler = OpenPostHandler
                });
        }

        private void OpenPostHandler(PostSummaryResponse post)
        {
            _navigationService.NavigateTo<PostContentViewModel>(post.Slug);
        }

        public override void OnNavigatedTo()
        {
            RecentPosts.LoadPosts();
        }

        [RelayCommand]
        private void CreateTag()
        {
            _navigationService.SetNavigationRoot<TagListingViewModel>();
            _navigationService.NavigateTo<CreateTagViewModel>();
        }

        [RelayCommand]
        private void CreatePost()
        {
            _navigationService.SetNavigationRoot<MyPostsListingViewModel>();
            _navigationService.NavigateTo<CreatePostViewModel>();
        }

        public override void Dispose()
        {
            RecentPosts.Dispose();
            base.Dispose();
        }
    }
}