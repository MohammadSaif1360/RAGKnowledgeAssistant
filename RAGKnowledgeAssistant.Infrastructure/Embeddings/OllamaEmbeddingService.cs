using System.Net.Http.Json;
using System.Text.Json.Serialization;
using RAGKnowledgeAssistant.Application.Abstractions;

namespace RAGKnowledgeAssistant.Infrastructure.Embeddings;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;

    public OllamaEmbeddingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text cannot be empty.");

        var request = new
        {
            model = "nomic-embed-text",
            input = text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/embed", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(
            cancellationToken: cancellationToken);

        return result?.Embeddings?.FirstOrDefault()
            ?? throw new InvalidOperationException(
                "Ollama returned an empty embedding.");
    }

    private sealed class EmbeddingResponse
    {
        [JsonPropertyName("embeddings")]
        public List<float[]> Embeddings { get; set; } = [];
    }
}
