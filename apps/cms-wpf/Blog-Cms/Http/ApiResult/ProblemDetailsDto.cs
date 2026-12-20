namespace BlogCms.Http
{
    public sealed record ProblemDetailsDto
    {
        public string? Title { get; init; }
        public string? Detail { get; init; }
        public int? Status { get; init; }
        public Dictionary<string, string[]>? Errors { get; init; } //Validation errors
    }
}