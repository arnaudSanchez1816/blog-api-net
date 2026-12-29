namespace BlogCms.Factories
{
    using ViewModels.PostList;

    public interface IPostListViewModelFactory
    {
        PostListViewModel Create(FetchPostsDelegate fetchPostsDelegate, PostListOptions? options = null);
    }
}