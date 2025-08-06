namespace RagModule.Infrastructure.Configurations;

public class RagSettings
{
    public class GeminiAiSettings
    {
        public string ApiKey { get; set; } = "";
        public string ApiUrl { get; set; } = "";
    }

    public class OnnxSettings
    {
        public string ResourcesDir { get; set; } = "";
        public string ModelFilename { get; set; } = "";
        public string VocabFilename { get; set; } = "";
        public ushort VectorSize { get; set; } = 384;
    }

    public class QdrantSettings
    {
        public string Host { get; set; } = "http://localhost";
        public ushort Port { get; set; } = 6334;
        public string ApiKey { get; set; } = "";
        public IEnumerable<string>? Collections { get; set; } = [];
    }

    public OnnxSettings Onnx { get; set; } = new();
    public QdrantSettings Qdrant { get; set; } = new();
    public GeminiAiSettings GeminiAi { get; set; } = new();
}
