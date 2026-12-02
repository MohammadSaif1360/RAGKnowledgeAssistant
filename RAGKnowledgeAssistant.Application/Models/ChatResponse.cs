namespace RAGKnowledgeAssistant.Application.Models;

public class ChatResponse
{
    public string Answer { get; set; } = string.Empty;

    public List<SourceReference> Sources { get; set; } = [];

    public List<string> RetrievedChunkContents { get; set; } = [];
}

public class SourceReference
{
    public string DocumentName { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public float SimilarityScore { get; set; }
}
