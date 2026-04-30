using System.Net.Http.Json;
using Microsoft.Extensions.Options;

public class AhAuthService(
    IHttpClientFactory httpClientFactory,
    IOptions<AhOptions> options)
{
    private readonly AhOptions _options = options.Value;
    private string? _authToken;
    private DateTime? _expiresAt;

    public async Task<string> GetAuthTokenAsync()
    {
        if (_authToken != null && _expiresAt > DateTime.UtcNow)
        {
            return _authToken;
        }

        var httpClient = httpClientFactory.CreateClient("AhAuthService");
        var response = await httpClient.PostAsJsonAsync(_options.AuthPath, new { clientId = _options.ClientId });
        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<AhAuthTokenResponse>();
        if (tokenResponse == null)
        {
            throw new Exception("Failed to parse auth token response");
        }

        _authToken = tokenResponse.AccessToken;
        _expiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);

        return _authToken;
    }
}