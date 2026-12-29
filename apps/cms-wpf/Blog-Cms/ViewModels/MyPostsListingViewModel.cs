namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.Input;
    using Factories;
    using PostList;
    using Services.Navigation;
    using Services.PostEditorLauncher;
    using Stores.Posts;

    public partial class MyPostsListingViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;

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
            Posts = postListFactory.Create(postStore.GetMyPostsAsync,
                post =>
                {
                    postEditorLauncher.Open(post.Id);
                });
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