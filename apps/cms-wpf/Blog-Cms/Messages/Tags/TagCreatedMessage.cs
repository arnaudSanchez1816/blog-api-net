namespace BlogCms.Messages.Tags
{
    using BlogApi.Contracts.V1.Responses;

    public sealed record TagCreatedMessage(TagResponse Tag);
}