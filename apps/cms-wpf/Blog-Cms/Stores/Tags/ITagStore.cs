namespace BlogCms.Stores.Tags
{
    using System.Collections.ObjectModel;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Responses;
    using Http;

    public interface ITagStore
    {
        ReadOnlyObservableCollection<TagResponse> Tags { get; }
        bool IsLoaded { get; }

        Task<ApiResult> LoadAsync(bool forceRefresh = false, CancellationToken ct = default);
        Task<ApiResult<TagResponse>> CreateAsync(CreateTagRequest createTagRequest, CancellationToken ct = default);

        Task<ApiResult<TagResponse>> UpdateAsync(string tagSlug, UpdateTagRequest updateTagRequest,
            CancellationToken ct = default);

        Task<ApiResult> DeleteAsync(string slug, CancellationToken ct = default);
    }
}