namespace BlogCms.Utils
{
    /// <summary>
    /// Same limits as the API validators.
    /// </summary>
    public static class TagValidation
    {
        public const int NAME_MAX_LENGTH = 64;
        public const int SLUG_MAX_LENGTH = 64;
        public const string SLUG_PATTERN = "^[a-z0-9]+(?:-[a-z0-9]+)*$";

        public const string NAME_REQUIRED_MESSAGE = "Enter a name.";
        public const string SLUG_REQUIRED_MESSAGE = "Enter a slug.";

        public const string SLUG_FORMAT_MESSAGE =
            "Use only lowercase letters, numbers and single hyphens between words.";
    }
}