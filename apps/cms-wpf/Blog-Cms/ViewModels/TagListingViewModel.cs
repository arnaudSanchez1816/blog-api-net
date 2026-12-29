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
    using Stores;

    public partial class TagListingViewModel : NavigationPageViewModel, IRecipient<TagCreatedMessage>
    {
        private readonly IDialogService _dialogService;
        private readonly ILogger<TagListingViewModel> _logger;
        private readonly IUserSessionMessenger _messenger;
        private readonly INavigationService _navigationService;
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
            ITagStore tagStore, IUserSessionMessenger messenger, IDialogService dialogService)
        {
            _navigationService = navigationService;
            _logger = logger;
            _tagStore = tagStore;
            _messenger = messenger;
            _dialogService = dialogService;
            _tagStore.Tags.RegisterCollectionChanged(OnTagsCollectionChanged);
            _messenger.RegisterAll(this);
        }

        public override void OnNavigatedTo()
        {
            LoadTagsCommand.Execute(null);
        }

        public void Receive(TagCreatedMessage message)
        {
            _logger.LogInformation("Tag created !");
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
            EditTagDialogViewModel editTagDialogViewModel = new EditTagDialogViewModel(tag);
            bool confirmed = await _dialogService.ShowFormAsync(editTagDialogViewModel, ct);
            if (!confirmed)
            {
                return;
            }

            await _tagStore.UpdateAsync(tag.Slug,
                new UpdateTagRequest
                {
                    Name = editTagDialogViewModel.TagName,
                    Slug = editTagDialogViewModel.TagSlug
                },
                ct);
        }

        [RelayCommand]
        private async Task DeleteTag(TagResponse tag, CancellationToken ct)
        {
            bool confirmed = await _dialogService.ShowConfirmAsync("Delete tag?",
                $"Delete \"{tag.Name}\"? This cannot be undone.",
                "Delete",
                ct: ct);
            if (!confirmed)
            {
                return;
            }

            await _tagStore.DeleteAsync(tag.Slug, ct);
        }

        [RelayCommand]
        private async Task RefreshTags(CancellationToken ct)
        {
            await LoadTagsInternal(true, ct);
        }

        public override void Dispose()
        {
            _tagStore.Tags.UnregisterCollectionChanged(OnTagsCollectionChanged);
            _messenger.UnregisterAll(this);
            base.Dispose();
        }
    }
}