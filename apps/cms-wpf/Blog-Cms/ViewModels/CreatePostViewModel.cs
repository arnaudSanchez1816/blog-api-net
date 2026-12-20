namespace BlogCms.ViewModels
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Http;
    using Services.Navigation;
    using Stores.Posts;

    public partial class CreatePostViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IPostStore _postStore;

        public override string Title
        {
            get => "Create Post";
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CreatePostCommand))]
        public partial string PostTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public CreatePostViewModel(INavigationService navigationService, IPostStore postStore)
        {
            _navigationService = navigationService;
            _postStore = postStore;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCreateNewPost))]
        private async Task CreatePost(CancellationToken ct)
        {
            if (PostTitle.Length > 300)
            {
                ErrorMessage = "Post title must be 300 characters or less.";
                return;
            }

            CreatePostRequest request = new CreatePostRequest
            {
                Title = PostTitle
            };
            ApiResult<PostResponse> result = await _postStore.CreateAsync(request, ct);
            if (result.IsSuccess == false)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            _navigationService.GoBack();
        }

        private bool CanExecuteCreateNewPost()
        {
            return string.IsNullOrEmpty(PostTitle) == false;
        }
    }
}