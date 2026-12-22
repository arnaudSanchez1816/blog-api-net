namespace BlogCms.ViewModels
{
    using System.Collections.Immutable;
    using System.Windows;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CommunityToolkit.Mvvm.Messaging;
    using Controls.StateContentPresenter;
    using Dialogs;
    using Factory;
    using Http;
    using Messages.Messengers;
    using Messages.Tags;
    using Microsoft.Extensions.Logging;
    using Services.DialogService;
    using Services.NotificationService;
    using Services.WindowService;
    using Stores;
    using Stores.Posts;

    public partial class PostEditorViewModel : WindowViewModel, ICloseGuard, IRecipient<TagDeletedMessage>
    {
        private readonly IDialogService _dialogService;
        private readonly ILogger<PostEditorViewModel> _logger;
        private readonly IUserSessionMessenger _messenger;
        private readonly INotificationService _notificationService;
        private readonly IPostStore _postStore;
        private readonly ITagStore _tagStore;
        private readonly IViewModelFactory _viewModelFactory;

        private PostResponse? _postDetails;

        public override string Title
        {
            get => $"Edit : {PostTitle}{(HasUnsavedChanges ? " *" : string.Empty)}";
        }

        [ObservableProperty]
        private partial ImmutableHashSet<Guid> PostTags { get; set; }

        [ObservableProperty]
        public partial string PostTitle { get; private set; } = string.Empty;

        [ObservableProperty]
        public partial string PostBody { get; set; } = string.Empty;

        [ObservableProperty]
        public partial DateTimeOffset? PublicationDate { get; private set; }

        [ObservableProperty]
        public partial int ReadingTime { get; private set; }

        public bool HasUnsavedChanges
        {
            get
            {
                if (_postDetails == null)
                {
                    return false;
                }

                return PostTitle != _postDetails.Title ||
                       PostBody != _postDetails.Body ||
                       !PostTags.SetEquals(_postDetails.Tags.Select(t => t.Id));
            }
        }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        [ObservableProperty]
        public partial LoadState State { get; private set; }

        public PostEditorViewModel(Guid id, ILogger<PostEditorViewModel> logger,
            IDialogService dialogService, IViewModelFactory viewModelFactory, IUserSessionMessenger messenger,
            IPostStore postStore, ITagStore tagStore, INotificationService notificationService)
        {
            _logger = logger;
            _dialogService = dialogService;
            _viewModelFactory = viewModelFactory;
            _messenger = messenger;
            _postStore = postStore;
            _tagStore = tagStore;
            _notificationService = notificationService;
            PostTags = [];
            LoadPostDetailsCommand.Execute(id);
        }

        public Task<bool> ConfirmCloseAsync()
        {
            MessageBoxResult result = MessageBox.Show("Unsaved Changed", "Closing editor", MessageBoxButton.OKCancel);
            return Task.FromResult(result == MessageBoxResult.OK);
        }

        public void Receive(TagDeletedMessage message)
        {
            Guid deletedTagId = message.Tag.Id;
            PostTags = PostTags.Remove(deletedTagId);
            _postDetails = _postDetails! with { Tags = _postDetails.Tags.Where(t => t.Id != deletedTagId).ToList() };
        }

        [RelayCommand]
        private async Task LoadPostDetails(Guid id, CancellationToken ct)
        {
            State = LoadState.Loading;
            ErrorMessage = null;
            ApiResult<PostResponse> result = await _postStore.GetPostAsync(id, ct);
            if (!result.IsSuccess)
            {
                State = LoadState.Error;
                ErrorMessage = result.Error.Message;
            }
            else
            {
                State = LoadState.Loaded;
                _postDetails = result.Value;
                PostTitle = _postDetails.Title;
                PostBody = _postDetails.Body;
                ReadingTime = _postDetails.ReadingTime;
                PublicationDate = _postDetails.PublishedAt;
                PostTags = _postDetails.Tags.Select(t => t.Id).ToImmutableHashSet();

                // We register here to make sure that the post details is always not null in our handler
                _messenger.RegisterAll(this);
            }
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SavePost(CancellationToken ct)
        {
            ApiResult result = await _tagStore.LoadAsync(ct: ct);
            if (!result.IsSuccess)
            {
                _logger.LogError(result.Error.Message);
                return;
            }

            ApiResult<PostResponse> saveResult = await _postStore.UpdateAsync(_postDetails!.Slug,
                new UpdatePostRequest
                {
                    Body = PostBody,
                    Title = PostTitle,
                    Tags = _tagStore.Tags.Where(t => PostTags.Contains(t.Id))
                        .Select(t => t.Slug)
                        .ToList()
                },
                ct);
            if (saveResult.IsSuccess)
            {
                _postDetails = saveResult.Value;
                _notificationService.ShowSuccess("Saved", string.Empty, TimeSpan.FromSeconds(1));
                OnDirtyStateChanged();
            }
            else
            {
                _notificationService.ShowError("Save failed", "Please retry.", TimeSpan.FromSeconds(3));
                _logger.LogError(saveResult.Error.Message);
            }
        }

        [RelayCommand]
        private async Task EditPostTitle(CancellationToken ct)
        {
            if (State != LoadState.Loaded)
            {
                return;
            }

            EditPostTitleDialogViewModel editPostTitleDialogViewModel =
                _viewModelFactory.Create<EditPostTitleDialogViewModel>(PostTitle);
            bool confirmed = await _dialogService.ShowFormAsync(editPostTitleDialogViewModel, ct);
            if (!confirmed)
            {
                return;
            }

            PostTitle = editPostTitleDialogViewModel.PostTitle;
        }

        [RelayCommand]
        private async Task EditPostTags(CancellationToken ct)
        {
            if (State != LoadState.Loaded)
            {
                return;
            }

            EditPostTagsDialogViewModel dialogViewModel =
                _viewModelFactory.Create<EditPostTagsDialogViewModel>(PostTags);
            bool confirmed = await _dialogService.ShowFormAsync(dialogViewModel, ct);
            if (!confirmed)
            {
                return;
            }

            PostTags = dialogViewModel.SelectedTags.Select(t => t.Id).ToImmutableHashSet();
        }

        private bool CanSave()
        {
            return HasUnsavedChanges && State == LoadState.Loaded;
        }

        partial void OnPostTitleChanged(string value)
        {
            OnDirtyStateChanged();
        }

        partial void OnPostBodyChanged(string value)
        {
            OnDirtyStateChanged();
        }

        partial void OnPostTagsChanged(ImmutableHashSet<Guid> value)
        {
            OnDirtyStateChanged();
        }

        private void OnDirtyStateChanged()
        {
            OnPropertyChanged(nameof(HasUnsavedChanges));
            OnPropertyChanged(nameof(Title));
            SavePostCommand.NotifyCanExecuteChanged();
        }

        public override void Dispose()
        {
            _messenger.UnregisterAll(this);
            base.Dispose();
        }
    }
}