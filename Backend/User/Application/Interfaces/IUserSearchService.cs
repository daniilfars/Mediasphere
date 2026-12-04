using Shared.Domain;
using Application.Queries.SearchUsers;

namespace Application.Interfaces;
public interface IUserSearchService
{
    Task<Result<SearchUsersResponse>> SearchAsync(string searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken);
}
