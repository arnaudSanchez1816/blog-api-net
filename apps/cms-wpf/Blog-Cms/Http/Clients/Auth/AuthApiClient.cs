namespace BlogCms.Http.Clients
{
	using System.Net.Http;
	using BlogApi.Contracts.V1.Responses;
	using Microsoft.Extensions.Logging;
	using Models;

	public class AuthApiClient : ApiClientBase, IAuthApiClient
	{
		public AuthApiClient(HttpClient httpClient, ILogger<AuthApiClient> logger) : base(httpClient, logger)
		{
		}

		public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage =
				CreateRequestMessage(HttpMethod.Post, "api/v1/auth/login", content: request);
			return SendAsync<LoginResponse>(requestMessage, ct);
		}

		public Task<ApiResult> LogoutAsync(CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/auth/logout");
			return SendAsync(requestMessage, ct);
		}

		public Task<ApiResult<GetAccessTokenResponse>> RefreshTokenAsync(CancellationToken ct = default)
		{
			HttpRequestMessage requestMessage = CreateRequestMessage(HttpMethod.Get, "api/v1/auth/token");
			return SendAsync<GetAccessTokenResponse>(requestMessage, ct);
		}
	}
}