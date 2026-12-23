
using Healthcare.Application.Features.DocBrain.DTOs;
using Healthcare.Application.Features.DocBrain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;

namespace Healthcare.Infrastructure.Services;

public class DocBrainService : IDocBrainService
{
    private readonly HttpClient _httpClient;

    public DocBrainService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Upload PDF to Python DocBrain API
    public async Task<DocBrainUploadResponseDto> UploadDocumentAsync(
        IFormFile file)
    {
        using var content = new MultipartFormDataContent();

        using var fileStream = file.OpenReadStream();

        using var streamContent = new StreamContent(fileStream);

        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                file.ContentType == "application/pdf"
                    ? file.ContentType
                    : "application/pdf");

        content.Add(
            streamContent,
            "file",
            Path.GetFileName(file.FileName));

        var response = await _httpClient.PostAsync(
            "upload",
            content);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<DocBrainUploadResponseDto>();

        return result ?? throw new Exception(
            "Invalid response received from DocBrain.");
    }

    // Ask question from uploaded PDF
    public async Task<DocBrainAskResponseDto> AskQuestionAsync(
        string query)
    {
        var request = new
        {
            query = query
        };

        var response = await _httpClient.PostAsJsonAsync(
            "ask",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<DocBrainAskResponseDto>();

        return result ?? throw new Exception(
            "Invalid response received from DocBrain.");
    }
}
