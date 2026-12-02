using RAGKnowledgeAssistant.Application.Models;
using RAGKnowledgeAssistant.Domain.Entities;

namespace RAGKnowledgeAssistant.Application.Abstractions;

public interface IVectorStore
{
    void Add(DocumentChunk chunk);

    IReadOnlyList<VectorSearchResult> Search(
        float[] queryEmbedding,
        int topK = 3);
}

public record VectorSearchResult(
    DocumentChunk Chunk,
    float SimilarityScore);
