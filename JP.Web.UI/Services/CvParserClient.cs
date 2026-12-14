using System.Net.Http.Headers;
using System.Text.Json;
using JP.Web.UI.Models;

namespace JP.Web.UI.Services;

public sealed class CvParserClient
{
    private readonly HttpClient _httpClient;

    public CvParserClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CvParserResponse> ParseAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        using var multipart = new MultipartFormDataContent();
        await using var fileStream = file.OpenReadStream();
        using var fileContent = new StreamContent(fileStream);

        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase)
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.wordprocessingml.document");

        multipart.Add(fileContent, "file", Path.GetFileName(file.FileName));

        using var response = await _httpClient.PostAsync(
            "api/v1/cv-parser/extract",
            multipart,
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detail = "The CV parser could not process this file.";
            try
            {
                using var json = JsonDocument.Parse(responseBody);
                if (json.RootElement.TryGetProperty("detail", out var detailElement) &&
                    detailElement.ValueKind == JsonValueKind.String)
                {
                    detail = detailElement.GetString() ?? detail;
                }
            }
            catch (JsonException)
            {
                // Keep the safe default message. Do not surface raw provider errors.
            }

            throw new InvalidOperationException(detail);
        }

        return JsonSerializer.Deserialize<CvParserResponse>(
                   responseBody,
                   new JsonSerializerOptions(JsonSerializerDefaults.Web))
               ?? throw new InvalidOperationException("The CV parser returned an empty response.");
    }
}
