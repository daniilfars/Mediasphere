namespace Application.Interfaces;

public interface IUserSearchIndexer
{
    Task IndexAsync(Guid id, string userName, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
