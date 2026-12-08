using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BlogApi.Extensions
{
	public static class HttpClientExtensions
	{
		private const string JWT_AUTHORIZATION_SCHEME = "Bearer";

		extension(HttpClient client)
		{
			public Task<HttpResponseMessage> GetWithBearerAsync([StringSyntax("Uri")] string requestUri,
				string? bearerToken, CancellationToken ct = default)
			{
				return client.SendWithBearerAsync(HttpMethod.Get,
					new Uri(requestUri, UriKind.Relative),
					bearerToken,
					ct);
			}

			public Task<HttpResponseMessage> GetWithBearerAsync(Uri requestUri,
				string? bearerToken, CancellationToken ct = default)
			{
				return client.SendWithBearerAsync(HttpMethod.Get, requestUri, bearerToken, ct);
			}

			public Task<HttpResponseMessage> PutWithBearerAsJsonAsync<TValue>([StringSyntax("Uri")] string requestUri,
				TValue value,
				string? bearerToken,
				CancellationToken ct = default)
			{
				return client.SendWithBearerAsync(HttpMethod.Put, requestUri, value, bearerToken, ct);
			}

			public Task<HttpResponseMessage> PostWithBearerAsJsonAsync<TValue>([StringSyntax("Uri")] string requestUri,
				TValue value,
				string? bearerToken,
				CancellationToken ct = default)
			{
				return client.SendWithBearerAsync(HttpMethod.Post, requestUri, value, bearerToken, ct);
			}

			public Task<HttpResponseMessage> DeleteWithBearerAsync([StringSyntax("Uri")] string requestUri,
				string? bearerToken,
				CancellationToken ct = default)
			{
				return client.SendWithBearerAsync(HttpMethod.Delete,
					new Uri(requestUri, UriKind.Relative),
					bearerToken,
					ct);
			}

			private Task<HttpResponseMessage> SendWithBearerAsync(HttpMethod method,
				Uri requestUri, string? bearerToken, CancellationToken ct = default)
			{
				HttpRequestMessage request = new HttpRequestMessage(method, requestUri);
				if (bearerToken is not null)
				{
					request.Headers.Authorization =
						new AuthenticationHeaderValue(JWT_AUTHORIZATION_SCHEME, bearerToken);
				}

				return client.SendAsync(request, ct);
			}

			private Task<HttpResponseMessage> SendWithBearerAsync<TValue>(HttpMethod method,
				string requestUri, TValue value, string? bearerToken, CancellationToken ct = default)
			{
				HttpRequestMessage request = new HttpRequestMessage(method, requestUri);
				if (bearerToken is not null)
				{
					request.Headers.Authorization =
						new AuthenticationHeaderValue(JWT_AUTHORIZATION_SCHEME, bearerToken);
				}

				JsonContent content = JsonContent.Create(value);
				request.Content = content;

				return client.SendAsync(request, ct);
			}
		}
	}
}