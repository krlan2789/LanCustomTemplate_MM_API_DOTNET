namespace RagModule.Application.Abstractions;

public interface ITokenizer
{
    public int[] Tokenize(string text, int maxLength = 128);
}
