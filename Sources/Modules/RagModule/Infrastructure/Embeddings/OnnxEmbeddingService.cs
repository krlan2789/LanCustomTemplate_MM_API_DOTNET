using Microsoft.Extensions.Configuration;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using RagModule.Application.Abstractions;
using RagModule.Infrastructure.Configurations;
using RagModule.Infrastructure.Embeddings.Tokenizer;

namespace RagModule.Infrastructure.Embeddings;

public class OnnxEmbeddingService : IEmbeddingService
{
    private readonly InferenceSession _session;
    private readonly BasicTokenizer _tokenizer;
    private readonly int _vectorSize; // MiniLM-L6 embedding size

    public OnnxEmbeddingService(string moduleRootPath, IConfiguration config)
    {

        var onnxSettings = config.GetSection("RagSettings").Get<RagSettings>()?.Onnx ?? throw new InvalidOperationException("ONNX Settings missing");
        _session = new(Path.Combine(moduleRootPath, onnxSettings.ResourcesDir, onnxSettings.ModelFilename));
        _tokenizer = new(Path.Combine(moduleRootPath, onnxSettings.ResourcesDir, onnxSettings.VocabFilename));
        _vectorSize = onnxSettings.VectorSize;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken ct = default)
    {
        var tokenIds = _tokenizer.Tokenize(input);
        var attentionMask = tokenIds.Select(_ => 1L).ToArray(); // 1 for real tokens
        var tokenTypeIds = tokenIds.Select(_ => 0L).ToArray(); // all zero (single segment)

        var inputTensor = new DenseTensor<long>([1, tokenIds.Length]);
        var attentionTensor = new DenseTensor<long>([1, tokenIds.Length]);
        var tokenTypeTensor = new DenseTensor<long>([1, tokenIds.Length]);

        for (int i = 0; i < tokenIds.Length; i++)
        {
            inputTensor[0, i] = tokenIds[i];
            attentionTensor[0, i] = attentionMask[i];
            tokenTypeTensor[0, i] = tokenTypeIds[i];
        }

        var inputs = new[]
        {
            NamedOnnxValue.CreateFromTensor("input_ids", inputTensor),
            NamedOnnxValue.CreateFromTensor("attention_mask", attentionTensor),
            NamedOnnxValue.CreateFromTensor("token_type_ids", tokenTypeTensor)
        };

        using var results = _session.Run(inputs);
        var result = results[0].AsTensor<float>();
        var shape = result.Dimensions;

        // Mean pooling over token embeddings
        var avg = new float[_vectorSize];
        for (int t = 0; t < shape[1]; t++) // tokens
            for (int d = 0; d < _vectorSize; d++)
                avg[d] += result[0, t, d];

        for (int i = 0; i < _vectorSize; i++)
            avg[i] /= shape[1];

        return await Task.FromResult(avg);
    }
}