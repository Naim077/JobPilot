using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JP.Web.Service.Email;

public sealed class GmailApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GmailApiClient> _logger;

    public GmailApiClient(HttpClient httpClient, ILogger<GmailApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<GmailMessagePage> ListMessagesAsync(
        string accessToken,
        string query,
        string? pageToken,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var parameters = new List<string>
        {
            $"maxResults={Math.Clamp(pageSize, 1, 100)}",
            $"q={Uri.EscapeDataString(query)}"
        };

        if (!string.IsNullOrWhiteSpace(pageToken))
            parameters.Add($"pageToken={Uri.EscapeDataString(pageToken)}");

        var url = "https://gmail.googleapis.com/gmail/v1/users/me/messages?" +
                  string.Join("&", parameters);

        var json = await SendJsonAsync(
            () => CreateRequest(HttpMethod.Get, url, accessToken),
            cancellationToken);

        using (json)
        {
            var page = json.RootElement.Deserialize<GmailMessagePage>(JsonOptions) ?? new GmailMessagePage();
            page.Messages ??= [];
            return page;
        }
    }

    public async Task<GmailMessageResource> GetMessageAsync(
        string accessToken,
        string messageId,
        CancellationToken cancellationToken)
    {
        var url = $"https://gmail.googleapis.com/gmail/v1/users/me/messages/{Uri.EscapeDataString(messageId)}?format=full";
        var json = await SendJsonAsync(
            () => CreateRequest(HttpMethod.Get, url, accessToken),
            cancellationToken);

        using (json)
        {
            return json.RootElement.Deserialize<GmailMessageResource>(JsonOptions)
                   ?? throw new InvalidOperationException("Gmail returned an empty message.");
        }
    }

    private async Task<JsonDocument> SendJsonAsync(
        Func<HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var request = requestFactory();
                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (IsTransient(response.StatusCode) && attempt < maxAttempts)
                {
                    _logger.LogWarning(
                        "Gmail API returned transient HTTP {StatusCode}. Retrying attempt {Attempt}/{MaxAttempts}.",
                        (int)response.StatusCode,
                        attempt,
                        maxAttempts);

                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), cancellationToken);
                    continue;
                }

                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    throw new GmailApiException(
                        response.StatusCode,
                        $"Gmail API returned HTTP {(int)response.StatusCode}.");
                }

                return JsonDocument.Parse(body);
            }
            catch (HttpRequestException) when (attempt < maxAttempts)
            {
                _logger.LogWarning(
                    "Temporary network error calling Gmail API. Retrying attempt {Attempt}/{MaxAttempts}.",
                    attempt,
                    maxAttempts);

                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), cancellationToken);
            }
        }

        throw new HttpRequestException("Gmail API request failed after multiple attempts.");
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string url, string accessToken)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Accept.ParseAdd("application/json");
        return request;
    }

    private static bool IsTransient(HttpStatusCode statusCode)
        => statusCode is HttpStatusCode.RequestTimeout
            or HttpStatusCode.TooManyRequests
            or HttpStatusCode.InternalServerError
            or HttpStatusCode.BadGateway
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
}

public sealed class GmailApiException : Exception
{
    public GmailApiException(HttpStatusCode statusCode, string message) : base(message)
        => StatusCode = statusCode;

    public HttpStatusCode StatusCode { get; }
}

public sealed class GmailMessagePage
{
    [JsonPropertyName("messages")]
    public List<GmailMessageReference> Messages { get; set; } = [];

    [JsonPropertyName("nextPageToken")]
    public string? NextPageToken { get; set; }

    [JsonPropertyName("resultSizeEstimate")]
    public int ResultSizeEstimate { get; set; }
}

public sealed class GmailMessageReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("threadId")]
    public string ThreadId { get; set; } = string.Empty;
}

public sealed class GmailMessageResource
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("threadId")]
    public string ThreadId { get; set; } = string.Empty;

    [JsonPropertyName("snippet")]
    public string? Snippet { get; set; }

    [JsonPropertyName("internalDate")]
    public string? InternalDate { get; set; }

    [JsonPropertyName("labelIds")]
    public List<string> LabelIds { get; set; } = [];

    [JsonPropertyName("payload")]
    public GmailMessagePart? Payload { get; set; }
}

public sealed class GmailMessagePart
{
    [JsonPropertyName("filename")]
    public string? FileName { get; set; }

    [JsonPropertyName("mimeType")]
    public string? MimeType { get; set; }

    [JsonPropertyName("headers")]
    public List<GmailMessageHeader> Headers { get; set; } = [];

    [JsonPropertyName("body")]
    public GmailMessagePartBody? Body { get; set; }

    [JsonPropertyName("parts")]
    public List<GmailMessagePart> Parts { get; set; } = [];
}

public sealed class GmailMessageHeader
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}

public sealed class GmailMessagePartBody
{
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
