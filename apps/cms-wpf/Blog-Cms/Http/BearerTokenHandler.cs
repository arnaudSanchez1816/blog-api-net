namespace BlogCms.Http.Clients
{
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using Services.AuthService;

    /// <summary>
    /// Handle the process of retry when sending a request with an expired bearer token.
    /// </summary>
    public class BearerTokenHandler : DelegatingHandler
    {
        private readonly IAuthService _authService;

        public BearerTokenHandler(IAuthService authService)
        {
            _authService = authService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string? token = _authService.CurrentSession?.AccessToken;

            if (token is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode != HttpStatusCode.Unauthorized || token is null)
            {
                return response;
            }

            // If unauthorized receives, try to refresh the access token and retry the request
            ApiResult<string> result = await _authService.RefreshTokenAsync(token, cancellationToken);
            if (result.IsSuccess == false)
            {
                // Failed to get a new access token
                return response;
            }

            response.Dispose();
            HttpRequestMessage retryRequest = await CloneRequest(request);
            return await base.SendAsync(retryRequest, cancellationToken);
        }

        private static async Task<HttpRequestMessage> CloneRequest(HttpRequestMessage requestMessage)
        {
            HttpRequestMessage copiedRequest = new HttpRequestMessage(requestMessage.Method, requestMessage.RequestUri)
            {
                Version = requestMessage.Version
            };

            if (requestMessage.Content != null)
            {
                using MemoryStream memoryStream = new MemoryStream();
                await requestMessage.Content.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                copiedRequest.Content = new StreamContent(memoryStream);
                requestMessage.Content.Headers.ToList()
                    .ForEach(h => copiedRequest.Content.Headers.TryAddWithoutValidation(h.Key, h.Value));
            }

            requestMessage.Options.ToList().ForEach(o => copiedRequest.Options.TryAdd(o.Key, o.Value));
            requestMessage.Headers.ToList().ForEach(h => copiedRequest.Headers.TryAddWithoutValidation(h.Key, h.Value));
            return copiedRequest;
        }
    }
}