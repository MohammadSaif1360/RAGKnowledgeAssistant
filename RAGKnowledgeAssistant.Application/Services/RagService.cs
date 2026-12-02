using RAGKnowledgeAssistant.Application.Abstractions;
using RAGKnowledgeAssistant.Application.Models;

namespace RAGKnowledgeAssistant.Application.Services;

public class RagService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;
    private readonly IChatService _chatService;

    private const float MinimumSimilarity = 0.35f;

    public RagService(
        IEmbeddingService embeddingService,
        IVectorStore vectorStore,
        IChatService chatService)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
        _chatService = chatService;
    }

    public async Task<ChatResponse> AskAsync(
        string question,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(
            question, cancellationToken);

        var retrievedChunks = _vectorStore.Search(questionEmbedding, topK: 3);

        var relevantChunks = retrievedChunks
            .Where(x => x.SimilarityScore >= MinimumSimilarity)
            .ToList();

        if (relevantChunks.Count == 0)
        {
            return new ChatResponse
            {
                Answer = "I couldn't find relevant information in the available documents."
            };
        }

        var context = string.Join(
            "\n\n",
            relevantChunks.Select(x =>
                $"Document: {x.Chunk.DocumentName}\n" +
                $"Content: {x.Chunk.Content}"));

        var prompt = $"""
            Answer the user's question using the document context below.

            If the context does not contain the answer, say so.
            Do not invent facts.

            DOCUMENT CONTEXT:
            {context}

            USER QUESTION:
            {question}
            """;

        var answer = await _chatService.GenerateResponseAsync(
            prompt, cancellationToken);

        return new ChatResponse
        {
            Answer = answer,
            Sources = relevantChunks.Select(x => new SourceReference
            {
                DocumentName = x.Chunk.DocumentName,
                ChunkIndex = x.Chunk.ChunkIndex,
                SimilarityScore = x.SimilarityScore
            }).ToList(),
            RetrievedChunkContents = relevantChunks
                .Select(x =>
                    $"Chunk Index: {x.Chunk.ChunkIndex}\n" +
                    $"Similarity: {x.SimilarityScore}\n" +
                    $"Content: {x.Chunk.Content}")
                .ToList()
        };
    }
}
