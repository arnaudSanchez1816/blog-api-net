namespace BlogCms.Http.Clients
{
	using BlogApi.Contracts.V1.Responses;
	using Models;

	public interface IAuthApiClient
	{
		Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
		Task<ApiResult> LogoutAsync(CancellationToken ct = default);
		Task<ApiResult<GetAccessTokenResponse>> RefreshTokenAsync(CancellationToken ct = default);
	}
}