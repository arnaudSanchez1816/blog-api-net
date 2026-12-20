namespace BlogCms.Utils
{
    using System.Text.RegularExpressions;

    public static partial class SlugValidationUtils
    {
        [GeneratedRegex(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")]
        private static partial Regex SlugFormatRegex();

        public const int MAX_SLUG_LENGTH = 30;

        public static bool IsValidSlug(string potentialSlug)
        {
            if (string.IsNullOrEmpty(potentialSlug) || potentialSlug.Length > MAX_SLUG_LENGTH)
            {
                return false;
            }

            return SlugFormatRegex().IsMatch(potentialSlug);
        }
    }
}