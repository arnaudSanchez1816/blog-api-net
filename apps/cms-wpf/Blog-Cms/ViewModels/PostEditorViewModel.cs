namespace BlogCms.ViewModels
{
    using System.Collections.Immutable;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CommunityToolkit.Mvvm.Messaging;
    using Controls.StateContentPresenter;
    using Dialogs;
    using Extensions;
    using Factory;
    using Http;
    using Messages.Messengers;
    using Messages.Tags;
    using Microsoft.Extensions.Logging;
    using Services.DialogService;
    using Services.NotificationService;
    using Services.WindowService;
    using Stores.Tags;
    using Stores.Tags.Posts;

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
            get => $"Edit: {PostTitle}{(HasUnsavedChanges ? " *" : string.Empty)}";
        }

        /// <summary>
        /// When the last successful save completed. Null if nothing was saved since the editor opened.
        /// </summary>
        [ObservableProperty]
        public partial DateTimeOffset? LastSavedAt { get; private set; }

        /// <summary>
        /// Short message describing the error.
        /// </summary>
        [ObservableProperty]
        public partial string? LastSaveErrorLabel { get; private set; }

        /// <summary>
        /// Error of the last save attempt. Cleared on the next successful save only.
        /// </summary>
        [ObservableProperty]
        public partial ApiError? LastSaveError { get; private set; }

        [ObservableProperty]
        private partial ImmutableHashSet<Guid> PostTags { get; set; }

        [ObservableProperty]
        public partial string PostTitle { get; private set; } = string.Empty;

        [ObservableProperty]
        public partial string PostBody { get; set; } = string.Empty;

        [ObservableProperty]
        public partial DateTimeOffset? PublicationDate { get; private set; }

        public bool IsPublished
        {
            get => State == LoadState.Loaded && _postDetails?.PublishedAt != null;
        }

        public bool IsDraft
        {
            get => State == LoadState.Loaded && !IsPublished;
        }

        public bool CanDelete
        {
            get => State == LoadState.Loaded;
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanEdit))]
        [NotifyCanExecuteChangedFor(nameof(SavePostCommand))]
        public partial bool IsDeleting { get; private set; }

        public bool CanEdit
        {
            get => State == LoadState.Loaded && !IsDeleting;
        }

        [ObservableProperty]
        public partial int ReadingTime { get; private set; }

        public bool HasUnsavedChanges
        {
            get
            {
                if (State != LoadState.Loaded)
                {
                    return false;
                }

                if (_postDetails == null)
                {
                    return false;
                }

                return PostTitle != _postDetails.Title ||
                       PostBody != _postDetails.Body ||
                       !PostTags.SetEquals(_postDetails.Tags.Select(t => t.Id));
            }
        }

        public bool CanSave
        {
            get => HasUnsavedChanges && CanEdit;
        }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanEdit))]
        [NotifyCanExecuteChangedFor(nameof(DeletePostCommand),
            nameof(PublishPostCommand),
            nameof(HidePostCommand),
            nameof(SavePostCommand))]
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
            return _dialogService.ShowModalConfirmAsync("Unsaved changes",
                $"Your changes to \"{PostTitle}\" will be lost if you close the editor.",
                "Close without saving");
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
                ErrorMessage = ToPostUserMessage(result.Error);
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
            PostResponse baseline = _postDetails!;

            // Only send what changed
            List<string>? tagSlugs = null;
            if (!PostTags.SetEquals(baseline.Tags.Select(t => t.Id)))
            {
                ApiResult<List<string>> tagSlugsResult = await ResolveTagSlugsAsync(PostTags, ct);
                if (!tagSlugsResult.IsSuccess)
                {
                    OnSaveFailed(tagSlugsResult.Error);
                    return;
                }

                tagSlugs = tagSlugsResult.Value;
            }

            UpdatePostRequest request = new UpdatePostRequest
            {
                Title = PostTitle != baseline.Title ? PostTitle : null,
                Body = PostBody != baseline.Body ? PostBody : null,
                Tags = tagSlugs
            };

            ApiResult<PostResponse> saveResult = await _postStore.UpdateAsync(baseline.Slug, request, ct);
            if (!saveResult.IsSuccess)
            {
                OnSaveFailed(saveResult.Error);
                return;
            }

            // Update post details but not PostTitle or PostBody in case the user has modified them during the save operation
            _postDetails = saveResult.Value;
            ReadingTime = _postDetails.ReadingTime;
            PublicationDate = _postDetails.PublishedAt;
            LastSavedAt = DateTimeOffset.Now;
            LastSaveError = null;
            LastSaveErrorLabel = null;
            OnDirtyStateChanged();
        }

        private async Task<ApiResult<List<string>>> ResolveTagSlugsAsync(IReadOnlySet<Guid> tagIds,
            CancellationToken ct)
        {
            ApiResult loadResult = await _tagStore.LoadAsync(ct: ct);
            if (!loadResult.IsSuccess)
            {
                return loadResult.Error;
            }

            List<string> slugs = _tagStore.Tags.Where(t => tagIds.Contains(t.Id)).Select(t => t.Slug).ToList();
            if (slugs.Count != tagIds.Count)
            {
                // A selected tag is missing from the store. Fail rather than silently dropping it from the post.
                return new ApiError
                {
                    Kind = ApiErrorKind.Unexpected,
                    Message = "Some selected tags no longer exist. Review the post tags and retry."
                };
            }

            return slugs;
        }

        private void OnSaveFailed(ApiError error)
        {
            LastSaveError = error;
            LastSaveErrorLabel = error.Kind.ToShortLabel();
            _logger.LogError("Failed to save post {PostId}: {ErrorKind} {Message}",
                _postDetails!.Id,
                error.Kind,
                error.Message);
            _notificationService.ShowError("Save failed", ToPostUserMessage(error), TimeSpan.FromSeconds(3));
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

        [RelayCommand(CanExecute = nameof(CanDelete))]
        private async Task DeletePost(CancellationToken ct)
        {
            bool confirmed = await _dialogService.ShowConfirmAsync("Delete post?",
                "Are you sure you want to delete this post? This action cannot be undone.",
                "Delete",
                ct: ct);
            if (!confirmed)
            {
                return;
            }

            IsDeleting = true;
            try
            {
                ApiResult<PostResponse> result = await _postStore.DeleteAsync(_postDetails!.Slug, ct);
                if (!result.IsSuccess)
                {
                    _notificationService.ShowError("Failed to delete post",
                        ToPostUserMessage(result.Error),
                        TimeSpan.FromSeconds(3));
                    return;
                }

                RequestClose(true);
            }
            finally
            {
                IsDeleting = false;
            }
        }

        [RelayCommand(CanExecute = nameof(IsDraft))]
        private async Task PublishPost(CancellationToken ct)
        {
            bool confirmed = await _dialogService.ShowConfirmAsync("Publish post?",
                "Are you sure you want to make this post publicly visible?",
                "Publish",
                ct: ct);
            if (!confirmed)
            {
                return;
            }

            ApiResult result = await TogglePostPublicationStatus(true, ct);
            if (result.IsSuccess)
            {
                _notificationService.ShowSuccess("Success", "Post is now publicly visible");
            }
        }

        [RelayCommand(CanExecute = nameof(IsPublished))]
        private async Task HidePost(CancellationToken ct)
        {
            bool confirmed = await _dialogService.ShowConfirmAsync("Hide post?",
                "This post will no longer be publicly visible.",
                "Hide",
                ct: ct);
            if (!confirmed)
            {
                return;
            }

            ApiResult result = await TogglePostPublicationStatus(false, ct);
            if (result.IsSuccess)
            {
                _notificationService.ShowSuccess("Success", "Post is no longer visible");
            }
        }

        private async Task<ApiResult> TogglePostPublicationStatus(bool isPublished, CancellationToken ct)
        {
            ApiResult<PostResponse> result = await _postStore.UpdateAsync(_postDetails!.Slug,
                new UpdatePostRequest
                {
                    IsPublished = isPublished
                },
                ct);
            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to update post visibility {PostId}: {ErrorKind} {Message}",
                    _postDetails!.Id,
                    result.Error.Kind,
                    result.Error.Message);
                _notificationService.ShowError("Publication status update failed",
                    ToPostUserMessage(result.Error),
                    TimeSpan.FromSeconds(3));
                return result;
            }

            _postDetails = result.Value;
            ReadingTime = _postDetails.ReadingTime;
            PublicationDate = _postDetails.PublishedAt;
            OnDirtyStateChanged();
            return result;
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
            OnPropertyChanged(nameof(IsPublished));
            OnPropertyChanged(nameof(IsDraft));
            SavePostCommand.NotifyCanExecuteChanged();
            PublishPostCommand.NotifyCanExecuteChanged();
            HidePostCommand.NotifyCanExecuteChanged();
        }

        public override void Dispose()
        {
            _messenger.UnregisterAll(this);
            base.Dispose();
        }

        private static string ToPostUserMessage(ApiError error)
        {
            return error.Kind switch
            {
                ApiErrorKind.NotFound => "This post no longer exists.",
                _ => error.ToUserMessage()
            };
        }
    }
}