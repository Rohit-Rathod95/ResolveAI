using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ResolveAI.Application.DTOs.AI;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.AI;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Infrastructure.AI.Gemini;

public sealed class GeminiTicketAIProvider
    : ITicketAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;
    private readonly ILogger<GeminiTicketAIProvider> _logger;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public GeminiTicketAIProvider(
        HttpClient httpClient,
        IOptions<GeminiSettings> settings,
        ILogger<GeminiTicketAIProvider> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<TicketAIResult> AnalyzeAsync(
        TicketAIRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var payload = BuildRequest(request);

            var model = Uri.EscapeDataString(_settings.Model);

            var endpoint =
                $"v1beta/models/{model}:generateContent";

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                endpoint);

            httpRequest.Headers.Add(
                "x-goog-api-key",
                _settings.ApiKey);

            httpRequest.Content = JsonContent.Create(payload);

            using var response = await _httpClient.SendAsync(
                httpRequest,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Gemini request failed with status {StatusCode}",
                    (int)response.StatusCode);

                throw new AIProviderException(
                    "AI analysis service is currently unavailable.");
            }

            var responseBody =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            var generatedText = ExtractGeneratedText(responseBody);

            var output =
                JsonSerializer.Deserialize<GeminiTicketAIOutput>(
                    generatedText,
                    JsonOptions);

            if (output is null)
            {
                throw new AIProviderException(
                    "AI provider returned an empty analysis.");
            }

            return ValidateAndMap(output);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new AIProviderException(
                "AI analysis request timed out.");
        }
        catch (HttpRequestException)
        {
            throw new AIProviderException(
                "Unable to connect to the AI provider.");
        }
        catch (JsonException)
        {
            throw new AIProviderException(
                "AI provider returned an invalid response.");
        }
    }

    private static object BuildRequest(
        TicketAIRequest request)
    {
        var ticketData = JsonSerializer.Serialize(new
        {
            title = request.Title,
            description = request.Description
        });

        return new
        {
            systemInstruction = new
            {
                parts = new[]
                {
                    new
                    {
                        text = TicketAnalysisPrompt.Instructions
                    }
                }
            },

            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new
                        {
                            text = ticketData
                        }
                    }
                }
            },

            generationConfig = new
            {
                responseMimeType = "application/json",

                responseSchema =
                    TicketAnalysisPrompt.GetResponseSchema()
            }
        };
    }

    private static string ExtractGeneratedText(
        string responseBody)
    {
        using var document = JsonDocument.Parse(responseBody);

        var root = document.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates)
            || candidates.ValueKind != JsonValueKind.Array
            || candidates.GetArrayLength() == 0)
        {
            throw new AIProviderException(
                "AI provider returned no candidates.");
        }

        var candidate = candidates[0];

        if (!candidate.TryGetProperty(
                "finishReason", out var finishReason)
            || finishReason.ValueKind != JsonValueKind.String
            || finishReason.GetString() != "STOP")
        {
            throw new AIProviderException(
                "AI response generation was incomplete.");
        }

        if (!candidate.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Object
            || !content.TryGetProperty("parts", out var parts)
            || parts.ValueKind != JsonValueKind.Array)
        {
            throw new AIProviderException(
                "AI response content is missing.");
        }

        var textParts = new List<string>();

        foreach (var part in parts.EnumerateArray())
        {
            if (part.ValueKind != JsonValueKind.Object)
                continue;

            if (part.TryGetProperty("thought", out var thought)
                && thought.ValueKind == JsonValueKind.True)
            {
                continue;
            }

            if (part.TryGetProperty("text", out var text)
                && text.ValueKind == JsonValueKind.String)
            {
                var value = text.GetString();

                if (!string.IsNullOrWhiteSpace(value))
                    textParts.Add(value);
            }
        }

        if (textParts.Count == 0)
        {
            throw new AIProviderException(
                "AI provider returned no generated text.");
        }

        return string.Concat(textParts);
    }

    private TicketAIResult ValidateAndMap(
        GeminiTicketAIOutput output)
    {
        var category = ParseEnum<TicketCategory>(
            output.Category);

        var priority = ParseEnum<TicketPriority>(
            output.RecommendedPriority);

        var sentiment = ParseEnum<TicketSentiment>(
            output.Sentiment);

        if (output.ConfidenceScore < 0
            || output.ConfidenceScore > 1)
        {
            throw new AIProviderException(
                "AI returned an invalid confidence score.");
        }

        var summary = ValidateText(output.Summary, 2000);

        var recommendedAction = ValidateText(
            output.RecommendedAction,
            2000);

        return new TicketAIResult(
            category,
            priority,
            sentiment,
            summary,
            recommendedAction,
            output.ConfidenceScore,
            "Gemini",
            _settings.Model,
            TicketAnalysisPrompt.Version);
    }

    private static T ParseEnum<T>(string value)
        where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value)
            || !Enum.GetNames<T>().Contains(
                value,
                StringComparer.OrdinalIgnoreCase)
            || !Enum.TryParse<T>(value, true, out var result))
        {
            throw new AIProviderException(
                $"AI returned an invalid {typeof(T).Name}.");
        }

        return result;
    }

    private static string ValidateText(
        string value,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AIProviderException(
                "AI returned an empty required field.");
        }

        value = value.Trim();

        if (value.Length > maxLength)
        {
            throw new AIProviderException(
                "AI response exceeded the permitted length.");
        }

        return value;
    }
}