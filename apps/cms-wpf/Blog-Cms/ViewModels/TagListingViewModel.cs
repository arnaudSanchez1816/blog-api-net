namespace BlogCms.ViewModels
{
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CommunityToolkit.Mvvm.Messaging;
    using Controls.StateContentPresenter;
    using Dialogs;
    using Extensions;
    using Http;
    using Messages.Tags;
    using Messages.Messengers;
    using Microsoft.Extensions.Logging;
    using Services.DialogService;
    using Services.Navigation;
    using Services.NotificationService;
    using Stores;

    public partial class TagListingViewModel : NavigationPageViewModel
    {
        private readonly IDialogService _dialogService;
        private readonly ILogger<TagListingViewModel> _logger;
        private readonly INavigationService _navigationService;
        private readonly INotificationService _notificationService;
        private readonly ITagStore _tagStore;

        public ReadOnlyObservableCollection<TagResponse> Tags
        {
            get => _tagStore.Tags;
        }

        public override string Title
        {
            get => "Tags";
        }

        [ObservableProperty]
        public partial LoadState State { get; private set; }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public TagListingViewModel(INavigationService navigationService, ILogger<TagListingViewModel> logger,
            ITagStore tagStore, IDialogService dialogService, INotificationService notificationService)
        {
            _navigationService = navigationService;
            _logger = logger;
            _tagStore = tagStore;
            _dialogService = dialogService;
            _notificationService = notificationService;
            _tagStore.Tags.RegisterCollectionChanged(OnTagsCollectionChanged);
        }

        public override void OnNavigatedTo()
        {
            LoadTagsCommand.Execute(null);
        }

        private void OnTagsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (State is LoadState.Empty or LoadState.Loaded)
            {
                State = Tags.Count > 0 ? LoadState.Loaded : LoadState.Empty;
            }
        }

        [RelayCommand]
        private async Task LoadTags(CancellationToken ct)
        {
            await LoadTagsInternal(false, ct);
        }

        private async Task LoadTagsInternal(bool forceRefresh, CancellationToken ct)
        {
            State = LoadState.Loading;
            ErrorMessage = null;
            ApiResult result = await _tagStore.LoadAsync(forceRefresh, ct);
            if (result.IsSuccess == false)
            {
                State = LoadState.Error;
                ErrorMessage = "Failed to load tags.";
                _logger.LogError("Failed to load tags: {e}", result.Error);
                return;
            }

            State = Tags.Count > 0 ? LoadState.Loaded : LoadState.Empty;
        }

        [RelayCommand]
        private void CreateTag()
        {
            _navigationService.NavigateTo<CreateTagViewModel>();
        }

        [RelayCommand]
        private async Task EditTag(TagResponse tag, CancellationToken ct)
        {
            if (State != LoadState.Loaded)
            {
                return;
            }

            EditTagDialogViewModel editTagDialogViewModel = new EditTagDialogViewModel(tag);
            while (await _dialogService.ShowFormAsync(editTagDialogViewModel, ct))
            {
                ApiResult<TagResponse> result = await _tagStore.UpdateAsync(tag.Slug,
                    new UpdateTagRequest
                    {
                        Name = editTagDialogViewModel.TagName,
                        Slug = editTagDialogViewModel.TagSlug
                    },
                    ct);
                if (result.IsSuccess)
                {
                    return;
                }

                _logger.LogError("Failed to edit tag {TagId}: {ErrorKind} {Message}",
                    tag.Id,
                    result.Error.Kind,
                    result.Error.Message);
                editTagDialogViewModel.ErrorMessage = ToUserMessage(result.Error);
            }
        }

        [RelayCommand]
        private async Task DeleteTag(TagResponse tag, CancellationToken ct)
        {
            if (State != LoadState.Loaded)
            {
                return;
            }

            bool confirmed = await _dialogService.ShowConfirmAsync("Delete tag?",
                $"Delete \"{tag.Name}\"? This cannot be undone.",
                "Delete",
                ct: ct);
            if (!confirmed)
            {
                return;
            }

            ApiResult result = await _tagStore.DeleteAsync(tag.Slug, ct);
            if (result.IsSuccess == false)
            {
                _logger.LogError("Failed to delete tag {TagId}: {ErrorKind} {Message}",
                    tag.Id,
                    result.Error.Kind,
                    result.Error.Message);
                _notificationService.ShowError("Failed to delete tag",
                    ToUserMessage(result.Error),
                    TimeSpan.FromSeconds(3));
                return;
            }

            _notificationService.ShowSuccess("Success",
                "Tag deleted");
        }

        [RelayCommand]
        private async Task RefreshTags(CancellationToken ct)
        {
            await LoadTagsInternal(true, ct);
        }

        public override void Dispose()
        {
            _tagStore.Tags.UnregisterCollectionChanged(OnTagsCollectionChanged);
            base.Dispose();
        }

        private static string ToUserMessage(ApiError error)
        {
            return error.Kind switch
            {
                ApiErrorKind.Conflict => "Another tag already uses this slug.",
                ApiErrorKind.NotFound => "This tag no longer exists.",
                ApiErrorKind.Network => "Can't reach the server. Check your connection.",
                ApiErrorKind.Timeout => "The server took too long to respond.",
                _ => "Something went wrong. Please try again."
            };
        }
    }
}