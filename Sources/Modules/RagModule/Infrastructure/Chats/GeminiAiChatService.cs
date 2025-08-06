using RagModule.Application.Abstractions;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using RagModule.Infrastructure.Configurations;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using RagModule.Infrastructure.Chats.Dtos;

namespace RagModule.Infrastructure.Chats;

public class GeminiChatService : IChatService
{
    private readonly HttpClient _http;
    private readonly ILogger<GeminiChatService> _logger;
    private readonly string _apiUrl;
    private readonly string _apiKey;

    public GeminiChatService(ILogger<GeminiChatService> logger, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _logger = logger;
        var geminiSettings = config.GetSection("RagSettings").Get<RagSettings>()?.GeminiAi ?? throw new InvalidOperationException("Gemini AI Settings missing");
        _apiUrl = geminiSettings.ApiUrl;
        _apiKey = geminiSettings.ApiKey;
        _http = httpFactory.CreateClient(nameof(GeminiChatService));
    }

    public async Task<string> GetChatCompletionAsync(string prompt, CancellationToken ct = default)
    {
        var requestBody = new {
            contents = new[] {
                new {
                    role = "user",
                    parts = new[] {
                        new { text = prompt }
                    }
                }
            }
        };

        _http.DefaultRequestHeaders.Add("X-goog-api-key", _apiKey);
        _logger.LogInformation("Gemini AI Header:\nX-goog-api-key: {_apiKey}", _apiKey);

        string json = JsonSerializer.Serialize(requestBody);
        _logger.LogInformation("Gemini AI Body:\n{json}", json);

        var response = await _http.PostAsync($"{_apiUrl}", new StringContent(json, Encoding.UTF8, "application/json"), ct);
        _logger.LogInformation("Gemini AI Response:\n{response}", response);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<GeminiAiDto>(cancellationToken: ct);
        return result?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? "No response";
    }
}