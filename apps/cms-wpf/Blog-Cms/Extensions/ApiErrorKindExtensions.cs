namespace BlogCms.Extensions
{
    using Http;

    public static class ApiErrorKindExtensions
    {
        public static string ToShortLabel(this ApiErrorKind errorKind)
        {
            return errorKind switch
            {
                ApiErrorKind.NotFound => "Not found",
                ApiErrorKind.BadRequest => "Bad request",
                ApiErrorKind.Unauthorized => "Unauthorized",
                ApiErrorKind.Forbidden => "Forbidden",
                ApiErrorKind.Conflict => "Conflict",
                ApiErrorKind.TooManyRequests => "Too many requests",
                ApiErrorKind.ServerError => "Server error",
                ApiErrorKind.Network => "Network error",
                ApiErrorKind.Timeout => "Timeout",
                ApiErrorKind.Unexpected => "Unknown error",
                _ => throw new NotImplementedException()
            };
        }
    }
}