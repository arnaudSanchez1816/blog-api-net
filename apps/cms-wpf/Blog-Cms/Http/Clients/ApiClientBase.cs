namespace BlogCms.Http
{
    using System.Diagnostics.CodeAnalysis;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;
    using System.Text.Json;
    using Microsoft.Extensions.Logging;

    public abstract partial class ApiClientBase
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiClientBase> _logger;

        protected HttpClient HttpClient
        {
            get => _httpClient;
        }

        protected ApiClientBase(HttpClient httpClient, ILogger<ApiClientBase> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        protected static HttpRequestMessage CreateRequestMessage(HttpMethod method, [StringSyntax("Uri")] string uri,
            string? accessToken = null, object? content = null)
        {
            HttpRequestMessage requestMessage = new HttpRequestMessage(method, uri);
            if (accessToken is not null)
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            if (content is not null)
            {
                requestMessage.Content = JsonContent.Create(content);
            }

            return requestMessage;
        }

        protected async Task<ApiResult> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            HttpResponseMessage responseMessage;
            try
            {
                responseMessage = await _httpClient.SendAsync(request, ct);
            }
            catch (HttpRequestException e)
            {
                _logger.LogError(e, "Network error when sending request: {uri}", request.RequestUri);
                return new ApiError
                {
                    Kind = ApiErrorKind.Network,
                    Message = e.Message
                };
            }
            catch (TaskCanceledException) when (ct.IsCancellationRequested == false)
            {
                // Timeout
                LogTimeoutWhenSendingRequestUri(request.RequestUri);
                return new ApiError
                {
                    Kind = ApiErrorKind.Timeout
                };
            }

            using (responseMessage)
            {
                if (responseMessage.IsSuccessStatusCode)
                {
                    return ApiResult.Success();
                }

                return await ReadErrorAsync(responseMessage, ct);
            }
        }

        protected async Task<ApiResult<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request, ct);
            }
            catch (HttpRequestException e)
            {
                return new ApiError
                {
                    Kind = ApiErrorKind.Network,
                    Message = e.Message
                };
            }
            catch (TaskCanceledException) when (ct.IsCancellationRequested == false)
            {
                // Timeout
                return new ApiError
                {
                    Kind = ApiErrorKind.Timeout
                };
            }

            using (response)
            {
                if (response.IsSuccessStatusCode)
                {
                    T? content = await response.Content.ReadFromJsonAsync<T>(ct);
                    return content ??
                           throw new InvalidOperationException(
                               $"API returned an empty body for {request.RequestUri}.");
                }

                return await ReadErrorAsync(response, ct);
            }
        }

        private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
        {
            ProblemDetailsDto? problem = null;
            if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
            {
                try
                {
                    problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>(ct);
                }
                catch (JsonException)
                {
                    // Can't parse the error body
                }
            }

            int status = (int)response.StatusCode;
            ApiErrorKind kind = status switch
            {
                400 or 422 => ApiErrorKind.BadRequest,
                401 => ApiErrorKind.Unauthorized,
                403 => ApiErrorKind.Forbidden,
                404 => ApiErrorKind.NotFound,
                409 => ApiErrorKind.Conflict,
                429 => ApiErrorKind.TooManyRequests,
                >= 500 => ApiErrorKind.ServerError,
                _ => ApiErrorKind.Unexpected
            };

            return new ApiError
            {
                Kind = kind,
                Message = problem?.Detail ?? problem?.Title,
                StatusCode = status,
                ValidationErrors = problem?.Errors,
                RetryAfter = response.Headers.RetryAfter?.Delta
            };
        }

        [LoggerMessage(LogLevel.Debug, "Timeout when sending request: {uri}")]
        partial void LogTimeoutWhenSendingRequestUri(Uri? uri);
    }
}