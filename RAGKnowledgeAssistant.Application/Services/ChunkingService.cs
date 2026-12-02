using System.Text.RegularExpressions;

namespace RAGKnowledgeAssistant.Application.Services;

public class ChunkingService
{
    public List<string> SplitText(
        string text,
        int chunkSize = 800)
    {
        var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
            return chunks;

        string normalizedText = Regex.Replace(text, @"\s+", " ").Trim();

        var sentences = Regex.Split(normalizedText, @"(?<=[.!?])\s+")
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        var currentChunk = new List<string>();
        int currentLength = 0;

        foreach (var sentence in sentences)
        {
            if (currentLength > 0 && currentLength + sentence.Length + 1 > chunkSize)
            {
                chunks.Add(string.Join(" ", currentChunk));

                string lastSentence = currentChunk.Last();
                currentChunk = [lastSentence];
                currentLength = lastSentence.Length;
            }

            currentChunk.Add(sentence);
            currentLength += sentence.Length + 1;
        }

        if (currentChunk.Count > 0)
            chunks.Add(string.Join(" ", currentChunk));

        return chunks;
    }
}
