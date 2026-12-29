namespace BlogCms.Extensions
{
    using Http;

    public static class ApiErrorExtensions
    {
        public static string ToUserMessage(this ApiError error)
        {
            return error.Kind switch
            {
                ApiErrorKind.Network => "Can't reach the server. Check your connection.",
                ApiErrorKind.Timeout => "The server took too long to respond.",
                ApiErrorKind.TooManyRequests => "Too many requests. Please try again later.",
                _ => "Something went wrong. Please try again."
            };
        }
    }
}