namespace BlogCms.Messages.Posts
{
    using BlogApi.Contracts.V1.Responses;

    public record PostCreatedMessage(PostResponse Post);
}