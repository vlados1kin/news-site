namespace NewsSite.Application.NewsFeatures.Dto;

public record NewsDto
{
    public int Id { get; init; }
    
    public string Title { get; init; } = string.Empty;
    
    public string? ImageUrl { get; init; }
    
    public string Subtitle { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
    
    public DateTime CreatedAt { get; init; }
}