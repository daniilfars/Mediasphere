using Shared.Domain;
using Application.Queries.SearchPosts;

namespace Application.Interfaces;
public interface IPostSearchService
{
    Task<Result<SearchPostsResponse>> SearchAsync(string searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken);
}
