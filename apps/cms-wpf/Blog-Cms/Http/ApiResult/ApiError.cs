namespace BlogCms.Http
{
    public sealed record ApiError
    {
        public required ApiErrorKind Kind { get; init; }
        public string? Message { get; init; }

        public int? StatusCode { get; init; }
        public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; init; }
        public TimeSpan? RetryAfter { get; init; }
    }
}