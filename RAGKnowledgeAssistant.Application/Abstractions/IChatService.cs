namespace RAGKnowledgeAssistant.Application.Abstractions;

public interface IChatService
{
    Task<string> GenerateResponseAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}
