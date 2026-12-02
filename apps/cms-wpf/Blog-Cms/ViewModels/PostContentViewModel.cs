namespace BlogCms.ViewModels
{
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class PostContentViewModel : ViewModelBase
	{
		private readonly IBlogApiService _apiService;
		private readonly INavigationService _navigationService;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(Title), nameof(Body), nameof(PublicationDate), nameof(ReadingTime))]
		public partial PostResponse? PostDetails { get; private set; }

		public string Title
		{
			get => PostDetails?.Title ?? string.Empty;
		}

		public string Body
		{
			get => PostDetails?.Body ?? string.Empty;
		}

		public string PublicationDate
		{
			get => PostDetails is null ? string.Empty : PostDetails.PublishedAt?.ToString("d") ?? "Unpublished";
		}

		public string ReadingTime
		{
			get => PostDetails is null ? string.Empty : $"{PostDetails.ReadingTime} min read";
		}

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		public PostContentViewModel(INavigationService navigationService, IBlogApiService apiService, string postSlug)
		{
			_apiService = apiService;
			_navigationService = navigationService;
			LoadPostDetailsCommand.Execute(postSlug);
		}

		[RelayCommand]
		private async Task LoadPostDetails(string slug)
		{
			ErrorMessage = null;
			try
			{
				PostDetails = await _apiService.GetPostAsync(slug);
			}
			catch (Exception e)
			{
				ErrorMessage = $"Failed to load post content: {e.Message}";
				Console.Error.WriteLine(e);
			}
		}

		[RelayCommand]
		private void GoBack()
		{
			_navigationService.NavigateTo<PostsViewModel>();
		}
	}
}