namespace BlogCms.ViewModels
{
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Http;
    using Microsoft.Extensions.Logging;
    using Services.Navigation;
    using Stores;
    using Utils;

    public partial class CreateTagViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ITagStore _tagStore;
        private readonly ILogger<CreateTagViewModel> _logger;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CreateNewTagCommand))]
        public partial string TagName { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CreateNewTagCommand))]
        public partial string TagSlug { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasErrorMessage))]
        public partial string? ErrorMessage { get; private set; }

        public bool HasErrorMessage
        {
            get => string.IsNullOrEmpty(ErrorMessage) == false;
        }

        public override string Title
        {
            get => "Create Tag";
        }

        public CreateTagViewModel(INavigationService navigationService, ILogger<CreateTagViewModel> logger,
            ITagStore tagStore)
        {
            _navigationService = navigationService;
            _logger = logger;
            _tagStore = tagStore;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCreateNewTag))]
        private async Task CreateNewTag(CancellationToken ct)
        {
            ErrorMessage = null;
            if (SlugValidationUtils.IsValidSlug(TagSlug) == false)
            {
                ErrorMessage =
                    "Tag slug must be 30 characters or less and includes only alphanumeric and \'-\' characters";
                return;
            }

            CreateTagRequest createTagRequest = new CreateTagRequest
            {
                Name = TagName,
                Slug = TagSlug
            };
            ApiResult<TagResponse> tagResponse = await _tagStore.CreateAsync(createTagRequest, ct);
            if (tagResponse.IsSuccess == false)
            {
                ErrorMessage = $"Failed to create new tag: {tagResponse.Error.Message}";
                return;
            }

            _navigationService.GoBack();
        }

        private bool CanExecuteCreateNewTag()
        {
            return string.IsNullOrEmpty(TagName) == false && string.IsNullOrEmpty(TagSlug) == false;
        }
    }
}