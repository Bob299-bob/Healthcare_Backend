namespace Healthcare.Application.Features.DocBrain.DTOs;

public class DocBrainUploadResponseDto
{
    public string Message { get; set; } = string.Empty;

    public string Document { get; set; } = string.Empty;

    public int TotalChunks { get; set; }
}