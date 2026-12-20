namespace BlogCms.Messages.Posts
{
    using BlogApi.Contracts.V1.Responses;

    public record PostDeletedMessage(PostResponse Post);
}