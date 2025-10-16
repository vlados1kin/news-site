namespace NewsSite.Domain.Models;

public class News
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    
    public string? ImageUrl { get; set; }
    
    public string Subtitle { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}