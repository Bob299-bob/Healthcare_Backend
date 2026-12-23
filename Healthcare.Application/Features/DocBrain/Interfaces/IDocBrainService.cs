using Microsoft.AspNetCore.Http;

using Healthcare.Application.Features.DocBrain.DTOs;
namespace Healthcare.Application.Features.DocBrain.Interfaces;

public interface IDocBrainService
{
    Task<DocBrainUploadResponseDto> UploadDocumentAsync(
        IFormFile file);

    Task<DocBrainAskResponseDto> AskQuestionAsync(
        string query);
}