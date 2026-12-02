namespace RAGKnowledgeAssistant.Domain.Entities;

public class DocumentChunk
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string DocumentName { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public string Content { get; set; } = string.Empty;

    public float[] Embedding { get; set; } = [];

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
