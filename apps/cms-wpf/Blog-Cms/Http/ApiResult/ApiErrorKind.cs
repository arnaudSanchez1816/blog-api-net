namespace BlogCms.Http
{
    public enum ApiErrorKind
    {
        BadRequest, // 400, may include validation errors
        Unauthorized, // 401
        Forbidden, // 403
        NotFound, // 404
        Conflict, // 409
        TooManyRequests, // 429, rate limiting
        ServerError, // 5xx
        Network, // No response, could be dns or offline, etc...
        Timeout, // HttpClient.Timeout
        Unexpected
    }
}