using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.LabReports.Models;

namespace HdMyHealthMe.Infrastructure.Services.Gemini;

public class GeminiLabReportParserService : ILabReportParserService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;
    private readonly ILogger<GeminiLabReportParserService> _logger;

    public GeminiLabReportParserService(
        HttpClient httpClient,
        IOptions<GeminiSettings> settings,
        ILogger<GeminiLabReportParserService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<LabReportAnalysisResult> ParseLabReportAsync(
        byte[] fileBytes,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var apiKey = !string.IsNullOrWhiteSpace(_settings.ApiKey)
            ? _settings.ApiKey
            : Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini API key is not configured. Please set 'GeminiSettings:ApiKey' in appsettings.json or the 'GEMINI_API_KEY' environment variable.");
        }

        var base64Data = Convert.ToBase64String(fileBytes);
        var mimeType = NormalizeMimeType(contentType);

        const string promptText = """
            You are a medical laboratory report analyzer. Analyze the provided lab report (PDF or image).
            Extract all key laboratory details and test results into a structured JSON format.

            Schema requirements:
            {
              "patientName": "Full name of the patient if present",
              "reportDate": "Report date or sample date",
              "laboratoryName": "Name of the laboratory or hospital",
              "testResults": [
                {
                  "testName": "Exact name of the test / marker (e.g. SERUM CHOLESTEROL - TOTAL, T.S.H.)",
                  "value": "Measured result value (e.g. 154.5, 1.894, Positive)",
                  "unit": "Unit of measurement (e.g. mg/dL, microIu/mL, mmol/L)",
                  "flag": "Flag if present e.g. L, H, Abnormal, High, Low, Normal",
                  "referenceRange": "Reference range or normal values (e.g. 140.0 - 239.0, 0.55 - 4.78)",
                  "comments": "Any comments or method notes specific to this test"
                }
              ]
            }

            Extract EVERY test item listed in the report. Respond ONLY with valid JSON.
            """;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = promptText },
                        new
                        {
                            inlineData = new
                            {
                                mimeType = mimeType,
                                data = base64Data
                            }
                        }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json"
            }
        };

        var requestJson = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        var baseUrl = _settings.BaseUrl.TrimEnd('/');
        var model = _settings.Model;
        var requestUrl = $"{baseUrl}/models/{model}:generateContent?key={apiKey}";

        _logger.LogInformation("Sending lab report to Gemini AI model '{Model}'...", model);

        var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        var responseString = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Gemini API call failed with status code {StatusCode}: {Response}", response.StatusCode, responseString);
            throw new HttpRequestException($"Gemini API error ({response.StatusCode}): {responseString}");
        }

        var jsonText = ExtractContentText(responseString);
        if (string.IsNullOrWhiteSpace(jsonText))
        {
            _logger.LogWarning("Gemini API returned an empty response text.");
            return new LabReportAnalysisResult();
        }

        // Clean markdown backticks if present
        jsonText = CleanJsonText(jsonText);

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var parsedResult = JsonSerializer.Deserialize<LabReportAnalysisResult>(jsonText, options)
                ?? new LabReportAnalysisResult();

            parsedResult.RawJson = jsonText;
            return parsedResult;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Gemini JSON output: {JsonText}", jsonText);
            return new LabReportAnalysisResult
            {
                RawJson = jsonText
            };
        }
    }

    private static string NormalizeMimeType(string contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType)) return "application/pdf";

        var lower = contentType.ToLowerInvariant();
        if (lower.Contains("pdf")) return "application/pdf";
        if (lower.Contains("png")) return "image/png";
        if (lower.Contains("jpeg") || lower.Contains("jpg")) return "image/jpeg";
        if (lower.Contains("webp")) return "image/webp";
        if (lower.Contains("gif")) return "image/gif";
        if (lower.Contains("bmp")) return "image/bmp";
        if (lower.Contains("tiff")) return "image/tiff";

        return contentType;
    }

    private static string ExtractContentText(string rawResponseBody)
    {
        try
        {
            using var doc = JsonDocument.Parse(rawResponseBody);
            var root = doc.RootElement;

            if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var candidate = candidates[0];
                if (candidate.TryGetProperty("content", out var contentElement) &&
                    contentElement.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0)
                {
                    var firstPart = parts[0];
                    if (firstPart.TryGetProperty("text", out var textProp))
                    {
                        return textProp.GetString() ?? string.Empty;
                    }
                }
            }
        }
        catch
        {
            // Ignore parsing errors and fallback to returning raw text
        }

        return rawResponseBody;
    }

    private static string CleanJsonText(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed.Substring(7);
        }
        else if (trimmed.StartsWith("```"))
        {
            trimmed = trimmed.Substring(3);
        }

        if (trimmed.EndsWith("```"))
        {
            trimmed = trimmed.Substring(0, trimmed.Length - 3);
        }

        return trimmed.Trim();
    }
}
