using System.Text.Json.Serialization;

namespace BlogApi.Contracts.V1.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<PostSortOption>))]
public enum PostSortOption
{
	[JsonStringEnumMemberName(PostSortOptionConstants.ID_ASCENDING)]
	IdAscending,

	[JsonStringEnumMemberName(PostSortOptionConstants.ID_DESCENDING)]
	IdDescending,

	[JsonStringEnumMemberName(PostSortOptionConstants.PUBLISHED_AT_ASCENDING)]
	PublishedAtAscending,

	[JsonStringEnumMemberName(PostSortOptionConstants.PUBLISHED_AT_DESCENDING)]
	PublishedAtDescending
}

public static class PostSortOptionConstants
{
	public const string ID_ASCENDING = "id";
	public const string ID_DESCENDING = "-id";
	public const string PUBLISHED_AT_ASCENDING = "publishedAt";
	public const string PUBLISHED_AT_DESCENDING = "-publishedAt";
}

public static class PostSortOptionsExtensions
{
	public static string ToQueryString(this PostSortOption sortOption)
	{
		return sortOption switch
		{
			PostSortOption.IdAscending => PostSortOptionConstants.ID_ASCENDING,
			PostSortOption.IdDescending => PostSortOptionConstants.ID_DESCENDING,
			PostSortOption.PublishedAtAscending => PostSortOptionConstants.PUBLISHED_AT_ASCENDING,
			PostSortOption.PublishedAtDescending => PostSortOptionConstants.PUBLISHED_AT_DESCENDING,
			_ => throw new NotSupportedException()
		};
	}
}