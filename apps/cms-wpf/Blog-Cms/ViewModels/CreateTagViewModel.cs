namespace BlogCms.ViewModels
{
    using System.ComponentModel.DataAnnotations;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Extensions;
    using Http;
    using Microsoft.Extensions.Logging;
    using Services.Navigation;
    using Stores.Tags;
    using Utils;

    public partial class CreateTagViewModel : NavigationPageViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ITagStore _tagStore;
        private readonly ILogger<CreateTagViewModel> _logger;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = TagValidation.NAME_REQUIRED_MESSAGE)]
        [MaxLength(TagValidation.NAME_MAX_LENGTH)]
        public partial string TagName { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = TagValidation.SLUG_REQUIRED_MESSAGE)]
        [MaxLength(TagValidation.SLUG_MAX_LENGTH)]
        [RegularExpression(TagValidation.SLUG_PATTERN, ErrorMessage = TagValidation.SLUG_FORMAT_MESSAGE)]
        public partial string TagSlug { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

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

        [RelayCommand]
        private async Task CreateNewTag(CancellationToken ct)
        {
            ErrorMessage = null;
            ValidateAllProperties();
            if (HasErrors)
            {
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
                _logger.LogError("Failed to create tag : {ErrorKind} {Message}",
                    tagResponse.Error.Kind,
                    tagResponse.Error.Message);
                ErrorMessage = ToTagUserMessage(tagResponse.Error);
                return;
            }

            _navigationService.GoBack();
        }

        private static string ToTagUserMessage(ApiError error)
        {
            return error.Kind switch
            {
                ApiErrorKind.Conflict => "Another tag already uses this slug.",
                ApiErrorKind.NotFound => "This tag no longer exists.",
                _ => error.ToUserMessage()
            };
        }
    }
}