namespace BlogCms.ViewModels
{
	using System.Windows;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Controls.StateContentPresenter;
	using Dialogs;
	using Http;
	using Http.Clients;
	using Microsoft.Extensions.Logging;
	using Services.DialogService;
	using Services.WindowService;

	public partial class PostEditorViewModel : WindowViewModel, ICloseGuard
	{
		private readonly IBlogApiClient _apiClient;
		private readonly IDialogService _dialogService;
		private readonly ILogger<PostEditorViewModel> _logger;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(Title))]
		private partial PostResponse? PostDetails { get; set; }

		public override string Title
		{
			get => PostDetails != null ? $"Edit : {PostDetails.Title}" : "Edit Post";
		}

		[ObservableProperty]
		public partial string PostTitle { get; set; } = string.Empty;

		[ObservableProperty]
		public partial string PostBody { get; set; } = string.Empty;

		[ObservableProperty]
		public partial DateTimeOffset? PublicationDate { get; private set; }

		[ObservableProperty]
		public partial int ReadingTime { get; private set; }

		public bool HasUnsavedChanges
		{
			get => true;
		}

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial LoadState State { get; private set; }

		public PostEditorViewModel(Guid id, IBlogApiClient apiClient, ILogger<PostEditorViewModel> logger,
			IDialogService dialogService)
		{
			_apiClient = apiClient;
			_logger = logger;
			_dialogService = dialogService;
			LoadPostDetailsCommand.Execute(id);
		}

		public Task<bool> ConfirmCloseAsync()
		{
			MessageBoxResult result = MessageBox.Show("Unsaved Changed", "Closing editor", MessageBoxButton.OKCancel);
			return Task.FromResult(result == MessageBoxResult.OK);
		}

		[RelayCommand]
		private async Task LoadPostDetails(Guid id, CancellationToken ct)
		{
			State = LoadState.Loading;
			ErrorMessage = null;
			ApiResult<PostResponse> result = await _apiClient.GetPostAsync(id, ct);
			if (result.IsSuccess == false)
			{
				State = LoadState.Error;
				ErrorMessage = result.Error.Message;
			}
			else
			{
				State = LoadState.Loaded;
				PostDetails = result.Value;
				PostTitle = PostDetails.Title;
				PostBody = PostDetails.Body;
				ReadingTime = PostDetails.ReadingTime;
				PublicationDate = PostDetails.PublishedAt;
			}
		}

		[RelayCommand]
		private async Task SavePost(CancellationToken ct)
		{
			_logger.LogInformation("Saved !");
		}

		[RelayCommand]
		private async Task EditPostTitle(CancellationToken ct)
		{
			EditPostTitleDialogViewModel editPostTitleDialogViewModel = new EditPostTitleDialogViewModel(PostTitle);
			bool confirmed = await _dialogService.ShowFormAsync(editPostTitleDialogViewModel, ct);
			if (!confirmed)
			{
				return;
			}

			PostTitle = editPostTitleDialogViewModel.PostTitle;
		}
	}
}