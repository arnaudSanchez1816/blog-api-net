namespace BlogCms.Messages
{
	using BlogApi.Contracts.V1.Responses;

	public sealed record TagUpdatedMessage(TagResponse Tag);
}