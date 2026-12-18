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
		private PostResponse? _postDetails;

		public override string Title
		{
			get => $"Edit : {PostTitle}{(HasUnsavedChanges ? " *" : string.Empty)}";
		}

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
						PostBody != _postDetails.Body;
			}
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
				_postDetails = result.Value;
				PostTitle = _postDetails.Title;
				PostBody = _postDetails.Body;
				ReadingTime = _postDetails.ReadingTime;
				PublicationDate = _postDetails.PublishedAt;
			}
		}

		[RelayCommand(CanExecute = nameof(HasUnsavedChanges))]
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

		partial void OnPostTitleChanged(string value)
		{
			OnDirtyStateChanged();
		}

		partial void OnPostBodyChanged(string value)
		{
			OnDirtyStateChanged();
		}

		private void OnDirtyStateChanged()
		{
			OnPropertyChanged(nameof(HasUnsavedChanges));
			OnPropertyChanged(nameof(Title));
			SavePostCommand.NotifyCanExecuteChanged();
		}
	}
}