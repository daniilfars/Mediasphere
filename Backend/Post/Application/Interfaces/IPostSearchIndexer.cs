using Application.Models;

namespace Application.Interfaces;

public interface IPostSearchIndexer
{
    Task IndexAsync(PostSearchDocument document, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task IncrementLikesAsync(Guid postId, int delta, CancellationToken cancellationToken);
}
