
using Microsoft.AspNetCore.Mvc;
using RAGKnowledgeAssistant.Application.Abstractions;
using RAGKnowledgeAssistant.Application.Services;
using RAGKnowledgeAssistant.Domain.Entities;
using RAGKnowledgeAssistant.Infrastructure.Documents;

namespace RAGKnowledgeAssistant.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentService _documentService;
    private readonly ChunkingService _chunkingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public DocumentsController(
        DocumentService documentService,
        ChunkingService chunkingService,
        IEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _documentService = documentService;
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please upload a PDF file.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are supported.");

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest("Maximum file size is 10 MB.");

        using var stream = file.OpenReadStream();

        var extractedText = _documentService.ExtractText(stream);

        if (string.IsNullOrWhiteSpace(extractedText))
            return BadRequest("No readable text found in PDF.");

        var chunks = _chunkingService.SplitText(extractedText);

        int storedCount = 0;

        for (int i = 0; i < chunks.Count; i++)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(
                chunks[i],
                cancellationToken);

            var documentChunk = new DocumentChunk
            {
                DocumentName = Path.GetFileName(file.FileName),
                ChunkIndex = i,
                Content = chunks[i],
                Embedding = embedding
            };

            _vectorStore.Add(documentChunk);
            storedCount++;
        }

        return Ok(new
        {
            Message = "Document processed successfully.",
            DocumentName = Path.GetFileName(file.FileName),
            TotalChunks = storedCount
        });
    }
}
