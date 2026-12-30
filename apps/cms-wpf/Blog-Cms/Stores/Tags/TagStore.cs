namespace BlogCms.Stores.Tags
{
    using System.Collections.ObjectModel;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.Messaging;
    using Http;
    using Http.Clients;
    using Messages.Tags;
    using Messages.Messengers;
    using Microsoft.Extensions.Logging;

    public class TagStore : ITagStore
    {
        private readonly IBlogApiClient _apiClient;
        private readonly ILogger<TagStore> _logger;
        private readonly IUserSessionMessenger _messenger;

        private ObservableCollection<TagResponse> _tags;

        public ReadOnlyObservableCollection<TagResponse> Tags { get; }

        public bool IsLoaded { get; private set; }

        public TagStore(IBlogApiClient apiClient, ILogger<TagStore> logger,
            IUserSessionMessenger messenger)
        {
            _apiClient = apiClient;
            _logger = logger;
            _messenger = messenger;

            _tags = [];
            Tags = new ReadOnlyObservableCollection<TagResponse>(_tags);
        }

        public async Task<ApiResult> LoadAsync(bool forceRefresh = false, CancellationToken ct = default)
        {
            if (IsLoaded && !forceRefresh)
            {
                return ApiResult.Success();
            }

            ApiResult<GetTagsResponse> tagsResponse = await _apiClient.GetTagsAsync(ct);
            if (tagsResponse.IsSuccess == false)
            {
                return tagsResponse.Error;
            }

            _tags.Clear();
            foreach (TagResponse t in tagsResponse.Value.Tags)
            {
                _tags.Add(t);
            }

            IsLoaded = true;
            return tagsResponse;
        }

        public async Task<ApiResult<TagResponse>> CreateAsync(CreateTagRequest createTagRequest,
            CancellationToken ct = default)
        {
            ApiResult<TagResponse> tagResponse =
                await _apiClient.CreateTagAsync(createTagRequest, ct);
            if (tagResponse.IsSuccess == false)
            {
                return tagResponse;
            }

            _tags.Add(tagResponse.Value);
            _messenger.Send(new TagCreatedMessage(tagResponse.Value));
            return tagResponse;
        }

        public async Task<ApiResult<TagResponse>> UpdateAsync(string tagSlug, UpdateTagRequest updateTagRequest,
            CancellationToken ct = default)
        {
            ApiResult<TagResponse> tagResponse =
                await _apiClient.UpdateTagAsync(tagSlug, updateTagRequest, ct);
            if (tagResponse.IsSuccess == false)
            {
                return tagResponse;
            }

            ReplaceOrAddTag(tagResponse.Value);
            _messenger.Send(new TagUpdatedMessage(tagResponse.Value));

            return tagResponse;
        }

        public async Task<ApiResult> DeleteAsync(string slug, CancellationToken ct = default)
        {
            ApiResult result = await _apiClient.DeleteTagAsync(slug, ct);
            if (result.IsSuccess == false)
            {
                return result;
            }

            for (int i = _tags.Count - 1; i >= 0; i--)
            {
                TagResponse tag = _tags[i];
                if (tag.Slug == slug)
                {
                    _tags.RemoveAt(i);
                    _messenger.Send(new TagDeletedMessage(tag));
                    break;
                }
            }

            return result;
        }

        private void ReplaceOrAddTag(TagResponse tag)
        {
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