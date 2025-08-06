using System.Text.Json.Serialization;
using System.Text.Json;
using NotificationModule.Channels.Email;
using NotificationModule.Contracts;

namespace NotificationModule.Utilities;

public class NotificationPayloadConverter : JsonConverter<INotificationChannelPayload>
{
    public override INotificationChannelPayload? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Clone the JSON object to inspect type
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement.Clone();

        // Use some logic to identify the type (e.g., from external context)
        var type = ExtractType(root)?.ToLower(); // You may pass type separately
        return type switch
        {
            "email" => JsonSerializer.Deserialize<EmailChannelPayload>(root.GetRawText(), options),
            _ => throw new NotSupportedException($"Unknown type: {type}")
        };
    }

    public override void Write(Utf8JsonWriter writer, INotificationChannelPayload value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }

    private static string? ExtractType(JsonElement root)
    {
        return root.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : throw new JsonException("Missing 'type' property");
    }
}