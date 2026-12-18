namespace BlogCms.ViewModels
{
	using System.Windows;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Controls.StateContentPresenter;
	using Http;
	using Http.Clients;
	using Services.WindowService;

	public partial class PostEditorViewModel : WindowViewModel, ICloseGuard
	{
		private readonly IBlogApiClient _apiClient;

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

		public bool HasUnsavedChanges
		{
			get => true;
		}

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial LoadState State { get; private set; }

		public PostEditorViewModel(Guid id, IBlogApiClient apiClient)
		{
			_apiClient = apiClient;
			LoadPostDetailsCommand.Execute(id);
		}

		public Task<bool> ConfirmCloseAsync()
		{
			MessageBoxResult result = MessageBox.Show("Unsaved Changed", "Closing editor", MessageBoxButton.OKCancel);
			return Task.FromResult(result == MessageBoxResult.OK);
		}

		[RelayCommand]
		private async Task LoadPostDetails(Guid id)
		{
			State = LoadState.Loading;
			ErrorMessage = null;
			ApiResult<PostResponse> result = await _apiClient.GetPostAsync(id);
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
			}
		}
	}
}