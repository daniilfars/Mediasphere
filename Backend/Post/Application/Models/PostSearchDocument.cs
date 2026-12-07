using Shared.Extensions;

namespace Application.Models;

public class PostSearchDocument
{
    public Guid Id { get; set; }
    public Guid AuthorId { get; set; }
    public string UserName { get; set; } = null!;
    public string Content { get; set; } = null!;
    public long Likes { get; set; }
    public long Comments { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
