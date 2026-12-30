namespace BlogCms.ViewModels
{
    using System.ComponentModel.DataAnnotations;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Http;
    using Services.Navigation;
    using Stores.Tags.Posts;
    using Utils;

    public partial class CreatePostViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IPostStore _postStore;

        public override string Title
        {
            get => "Create Post";
        }

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = PostValidation.TITLE_REQUIRED_MESSAGE)]
        [MaxLength(PostValidation.TITLE_MAX_LENGTH)]
        public partial string PostTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public CreatePostViewModel(INavigationService navigationService, IPostStore postStore)
        {
            _navigationService = navigationService;
            _postStore = postStore;
        }

        [RelayCommand]
        private async Task CreatePost(CancellationToken ct)
        {
            ErrorMessage = null;
            ValidateAllProperties();
            if (HasErrors)
            {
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
    }
}