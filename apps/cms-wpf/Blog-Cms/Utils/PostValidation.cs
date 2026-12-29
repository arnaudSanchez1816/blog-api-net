namespace BlogCms.Utils
{
    /// <summary>
    /// Same limits as the API validators.
    /// </summary>
    public static class PostValidation
    {
        public const int TITLE_MAX_LENGTH = 300;
        public const string TITLE_REQUIRED_MESSAGE = "Enter a title.";
    }
}