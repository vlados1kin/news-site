namespace NewsSite.Domain.Models;

public class News : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    
    public string? ImageUrl { get; set; }
    
    public string Subtitle { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}