namespace BlogCms.Stores
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.Messaging;
	using Messages;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.BlogApi;

	public class TagStore : ITagStore
	{
		private readonly IBlogApiClient _apiClient;
		private readonly IAuthService _authService;
		private readonly ILogger<TagStore> _logger;
		private readonly IMessenger _messenger;

		private ObservableCollection<TagResponse> _tags;

		public ReadOnlyObservableCollection<TagResponse> Tags { get; }

		public bool IsLoaded { get; private set; }

		public TagStore(IBlogApiClient apiClient, IAuthService authService, ILogger<TagStore> logger,
			IMessenger messenger)
		{
			_apiClient = apiClient;
			_authService = authService;
			_logger = logger;
			_messenger = messenger;

			_tags = [];
			Tags = new ReadOnlyObservableCollection<TagResponse>(_tags);
		}

		public async Task LoadAsync(bool forceRefresh = false, CancellationToken ct = default)
		{
			if (IsLoaded && !forceRefresh)
			{
				return;
			}

			GetTagsResponse tagsResponse = await _apiClient.GetTagsAsync(ct);
			_tags.Clear();
			foreach (TagResponse t in tagsResponse.Tags)
			{
				_tags.Add(t);
			}

			IsLoaded = true;
		}

		public async Task<TagResponse> CreateAsync(CreateTagRequest createTagRequest, CancellationToken ct = default)
		{
			if (string.IsNullOrEmpty(_authService.AccessToken))
			{
				throw new InvalidOperationException("Access token is invalid");
			}

			TagResponse tagResponse =
				await _apiClient.CreateTagAsync(_authService.AccessToken, createTagRequest, ct);
			_tags ??= [];
			_tags.Add(tagResponse);
			_messenger.Send(new TagCreatedMessage(tagResponse));
			return tagResponse;
		}

		public async Task<TagResponse> UpdateAsync(string tagSlug, UpdateTagRequest updateTagRequest,
			CancellationToken ct = default)
		{
			if (string.IsNullOrEmpty(_authService.AccessToken))
			{
				throw new InvalidOperationException("Access token is invalid");
			}

			TagResponse tagResponse =
				await _apiClient.UpdateTagAsync(_authService.AccessToken, tagSlug, updateTagRequest, ct);
			ReplaceOrAddTag(tagResponse);
			_messenger.Send(new TagUpdatedMessage(tagResponse));

			return tagResponse;
		}

		public async Task DeleteAsync(string slug, CancellationToken ct = default)
		{
			if (string.IsNullOrEmpty(_authService.AccessToken))
			{
				throw new InvalidOperationException("Access token is invalid");
			}

			await _apiClient.DeleteTagAsync(_authService.AccessToken, slug, ct);
			for (int i = _tags.Count - 1; i >= 0; i--)
			{
				TagResponse tag = _tags[i];
				if (tag.Slug == slug)
				{
					_tags.RemoveAt(i);
					return;
				}
			}
		}

		private void ReplaceOrAddTag(TagResponse tag)
		{
			_tags ??= [];

			int index = -1;
			for (int i = 0; i < _tags.Count; i++)
			{
				TagResponse t = _tags[i];
				if (t.Id == tag.Id)
				{
					index = i;
					break;
				}
			}

			if (index != -1)
			{
				_tags[index] = tag;
			}
			else
			{
				_tags.Add(tag);
			}
		}
	}
}