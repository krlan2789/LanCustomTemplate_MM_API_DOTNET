using System.Text.Json.Serialization;

namespace RagModule.Infrastructure.Chats.Dtos;

public class GeminiAiDto
{
    [JsonPropertyName("candidates")]
    public List<Candidate> Candidates { get; set; } = [];

    public class Candidate
    {
        [JsonPropertyName("content")]
        public Content Content { get; set; } = default!;
    }

    public class Content
    {
        [JsonPropertyName("parts")]
        public List<Part> Parts { get; set; } = [];

        [JsonPropertyName("role")]
        public string Role { get; set; } = "";
    }

    public class Part
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";
    }
}