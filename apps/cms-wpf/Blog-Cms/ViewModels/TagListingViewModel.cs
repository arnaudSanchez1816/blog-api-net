namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class TagListingViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		private readonly IBlogApiClient _apiClient;
		private readonly ILogger<TagListingViewModel> _logger;

		[ObservableProperty]
		public partial ObservableCollection<TagResponse>? Tags { get; private set; }

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial TagListingState State { get; private set; }

		public TagListingViewModel(INavigationService navigationService, ILogger<TagListingViewModel> logger,
			IBlogApiClient apiClient)
		{
			_navigationService = navigationService;
			_logger = logger;
			_apiClient = apiClient;
			LoadTagsCommand.Execute(null);
		}

		[RelayCommand]
		private async Task LoadTags()
		{
			State = TagListingState.Loading;
			ErrorMessage = null;
			try
			{
				GetTagsResponse tagsResponse = await _apiClient.GetTagsAsync();
				Tags = new ObservableCollection<TagResponse>(tagsResponse.Tags);
				State = tagsResponse.Tags.Count > 0 ? TagListingState.Loaded : TagListingState.Loading;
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

		public enum TagListingState
		{
			Loading,
			Error,
			Empty,
			Loaded
		}
	}
}