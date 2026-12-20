namespace BlogCms.Factories
{
    using ViewModels.PostList;

    public interface IPostListViewModelFactory
    {
        PostListViewModel Create(FetchPostsDelegate fetchPostsDelegate, OpenPostDelegate openPostDelegate,
            PostListOptions? options = null);
    }
}