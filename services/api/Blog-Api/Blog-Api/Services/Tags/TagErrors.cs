namespace BlogApi.Services.Tags
{
    using Results;

    public static class TagErrors
    {
        public static class Codes
        {
            public const string NOT_FOUND = "Tags.NotFound";
        }

        public static Error NotFound(int index, string slug)
        {
            return new Error(Codes.NOT_FOUND, $"Tag '{slug}' does not exist.", ErrorType.Validation, $"Tags[{index}]");
        }

        public static Error NotFound(string slug)
        {
            return new Error(Codes.NOT_FOUND, $"Tag '{slug}' does not exist.", ErrorType.Validation);
        }
    }
}