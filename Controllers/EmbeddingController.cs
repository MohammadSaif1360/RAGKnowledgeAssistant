
using Microsoft.AspNetCore.Mvc;
using RAGKnowledgeAssistant.Application.Abstractions;

namespace RAGKnowledgeAssistant.Controllers;

[ApiController]
[Route("api/embedding")]
public class EmbeddingController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;

    public EmbeddingController(IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate(
        [FromBody] string text,
        CancellationToken cancellationToken)
    {
        var embedding = await _embeddingService.GenerateEmbeddingAsync(
            text,
            cancellationToken);

        return Ok(new
        {
            Dimension = embedding.Length,
            SampleValues = embedding.Take(10)
        });
    }
}
