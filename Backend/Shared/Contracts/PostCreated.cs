using Shared.Extensions;

namespace Shared.Contracts;

public interface PostCreated
{
    public Guid Id { get; }
    public Guid AuthorId { get; }
    public string UserName { get; }
    public string Content { get; }
    public long Likes { get; }
    public long Comments { get; }
    public string? ImageUrl { get; }
    public DateTime CreatedAt { get; }
}
