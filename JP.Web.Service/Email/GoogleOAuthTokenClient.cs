using System.Text.Json;
using System.Text.Json.Serialization;

namespace JP.Web.Service.Email;

public sealed class GoogleOAuthTokenClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GoogleOAuthTokenClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<GoogleOAuthTokenResponse> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var clientId = _configuration["GoogleOAuth:ClientId"];
        var clientSecret = _configuration["GoogleOAuth:ClientSecret"];

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            throw new InvalidOperationException(
                "GoogleOAuth:ClientId and GoogleOAuth:ClientSecret are required to refresh Gmail access tokens.");
        }

        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        });

        using var response = await _httpClient.PostAsync(
            "https://oauth2.googleapis.com/token",
            content,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Do not include the response body; provider responses can contain account details.
            throw new InvalidOperationException(
                $"Google OAuth token refresh failed with HTTP {(int)response.StatusCode}. Reconnect the mailbox if the refresh token was revoked.");
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var token = JsonSerializer.Deserialize<GoogleOAuthTokenResponse>(
            body,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (token is null || string.IsNullOrWhiteSpace(token.AccessToken))
            throw new InvalidOperationException("Google OAuth returned an empty access token.");

        return token;
    }
}

public sealed class GoogleOAuthTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }
}
