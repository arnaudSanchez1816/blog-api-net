namespace BlogCms.ViewModels
{
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.Input;
    using Factories;
    using PostList;
    using Services.Navigation;
    using Services.PostEditorLauncher;
    using Stores.Tags.Posts;

    public partial class MyPostsListingViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IPostEditorLauncher _postEditorLauncher;

        public PostListViewModel Posts { get; }

        public override string Title
        {
            get => "My Posts";
        }

        public MyPostsListingViewModel(IPostStore postStore,
            IPostListViewModelFactory postListFactory,
            INavigationService navigationService,
            IPostEditorLauncher postEditorLauncher)
        {
            _navigationService = navigationService;
            _postEditorLauncher = postEditorLauncher;
            Posts = postListFactory.Create(postStore.GetMyPostsAsync,
                new PostListOptions
                {
                    ViewPostHandler = OpenPostHandler,
                    EditPostHandler = EditPostHandler
                });
        }

        private void OpenPostHandler(PostSummaryResponse post)
        {
            _navigationService.NavigateTo<PostContentViewModel>(post.Slug);
        }

        private void EditPostHandler(PostSummaryResponse post)
        {
            _postEditorLauncher.Open(post.Id);
        }

        public override void OnNavigatedTo()
        {
            Posts.LoadPosts();
        }

        [RelayCommand]
        private void CreatePost()
        {
            _navigationService.NavigateTo<CreatePostViewModel>();
        }

        public override void Dispose()
        {
            Posts.Dispose();
            base.Dispose();
        }
    }
}