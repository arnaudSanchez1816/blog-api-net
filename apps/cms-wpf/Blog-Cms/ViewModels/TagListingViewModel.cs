namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using System.Collections.Specialized;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using CommunityToolkit.Mvvm.Messaging;
	using Dialogs;
	using Extensions;
	using Messages;
	using Microsoft.Extensions.Logging;
	using Services.DialogService;
	using Services.Navigation;
	using Stores;

	public partial class TagListingViewModel : ViewModelBase, INavigationAware, IRecipient<TagCreatedMessage>
	{
		public enum TagListingState
		{
			Loading,
			Error,
			Empty,
			Loaded
		}

		private readonly IDialogService _dialogService;
		private readonly ILogger<TagListingViewModel> _logger;
		private readonly IMessenger _messenger;
		private readonly INavigationService _navigationService;
		private readonly ITagStore _tagStore;

		public ReadOnlyObservableCollection<TagResponse> Tags
		{
			get => _tagStore.Tags;
		}

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial TagListingState State { get; private set; }

		public TagListingViewModel(INavigationService navigationService, ILogger<TagListingViewModel> logger,
			ITagStore tagStore, IMessenger messenger, IDialogService dialogService)
		{
			_navigationService = navigationService;
			_logger = logger;
			_tagStore = tagStore;
			_messenger = messenger;
			_dialogService = dialogService;
			_tagStore.Tags.RegisterCollectionChanged(OnTagsCollectionChanged);
			_messenger.RegisterAll(this);
		}

		public void OnNavigatedTo()
		{
			LoadTagsCommand.Execute(null);
		}

		public void Receive(TagCreatedMessage message)
		{
			_logger.LogInformation("Tag created !");
		}

		private void OnTagsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if (State is TagListingState.Empty or TagListingState.Loaded)
			{
				State = Tags.Count > 0 ? TagListingState.Loaded : TagListingState.Empty;
			}
		}

		[RelayCommand]
		private async Task LoadTags(CancellationToken ct)
		{
			await LoadTagsInternal(false, ct);
		}

		private async Task LoadTagsInternal(bool forceRefresh, CancellationToken ct)
		{
			State = TagListingState.Loading;
			ErrorMessage = null;
			try
			{
				await _tagStore.LoadAsync(forceRefresh, ct);
				State = Tags.Count > 0 ? TagListingState.Loaded : TagListingState.Empty;
			}
			catch (Exception e)
			{
				State = TagListingState.Error;
				ErrorMessage = $"Failed to load tags: {e.Message}";
				_logger.LogError(e, "Failed to load tags.");
			}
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
			bool confirmed = await _dialogService.ShowConfirmAsync("Delete tag",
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