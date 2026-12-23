
using Healthcare.Application.Features.DocBrain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DocBrainController : ControllerBase
{
    private readonly IDocBrainService _docBrainService;

    public DocBrainController(IDocBrainService docBrainService)
    {
        _docBrainService = docBrainService;
    }

    // Upload PDF document
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDocument(
        IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Please upload a valid PDF file."
            });
        }

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Only PDF files are allowed."
            });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return BadRequest(new
            {
                message = "Maximum PDF size is 10 MB."
            });
        }

        var result = await _docBrainService.UploadDocumentAsync(file);

        return Ok(result);
    }

    // Ask question from uploaded PDF
    [HttpPost("ask")]
    public async Task<IActionResult> AskQuestion(
        [FromBody] AskQuestionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(new
            {
                message = "Question cannot be empty."
            });
        }

        var result = await _docBrainService.AskQuestionAsync(
            request.Query);

        return Ok(result);
    }
}

// Question request model
public class AskQuestionRequest
{
    public string Query { get; set; } = string.Empty;
}
