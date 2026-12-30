namespace BlogCms.Stores.Tags.RefreshToken
{
    public interface IRefreshTokenStore
    {
        public RefreshTokenData? Load();
        public bool Save(RefreshTokenData tokenData);
        public void Clear();
    }
}