namespace BlogApi.Results
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Forbidden,
        Unauthorized
    }

    public sealed record Error(
        string Code,
        string Message,
        ErrorType Type,
        string? Field = null);
}