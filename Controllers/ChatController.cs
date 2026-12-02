
using Microsoft.AspNetCore.Mvc;
using RAGKnowledgeAssistant.Application.Models;
using RAGKnowledgeAssistant.Application.Services;

namespace RAGKnowledgeAssistant.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly RagService _ragService;

    public ChatController(RagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question cannot be empty.");

        var response = await _ragService.AskAsync(
            request.Question, cancellationToken);

        return Ok(response);
    }
}
