using RagModule.Application.Abstractions;

namespace RagModule.Infrastructure.Embeddings.Tokenizer;

public class BasicTokenizer : ITokenizer
{
    private readonly Dictionary<string, int> _vocab;

    public BasicTokenizer(string vocabPath)
    {
        _vocab = File.ReadAllLines(vocabPath)
            .Select((token, idx) => new { token, idx })
            .ToDictionary(x => x.token, x => x.idx);
    }

    public int[] Tokenize(string text, int maxLength = 128)
    {
        var tokens = text.ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(maxLength)
            .Select(t => _vocab.TryGetValue(t, out var id) ? id : _vocab["[UNK]"])
            .ToArray();

        return tokens;
    }
}