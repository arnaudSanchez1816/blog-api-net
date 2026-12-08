namespace BlogCms.Stores
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Responses;

	public interface ITagStore
	{
		ReadOnlyObservableCollection<TagResponse> Tags { get; }
		bool IsLoaded { get; }

		Task LoadAsync(bool forceRefresh = false, CancellationToken ct = default);
		Task<TagResponse> CreateAsync(CreateTagRequest createTagRequest, CancellationToken ct = default);

		Task<TagResponse> UpdateAsync(string tagSlug, UpdateTagRequest updateTagRequest,
			CancellationToken ct = default);

		Task DeleteAsync(string slug, CancellationToken ct = default);
	}
}