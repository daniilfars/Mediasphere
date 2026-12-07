using Application.Interfaces;
using MediatR;
using Shared.Domain;

namespace Application.Queries.SearchPosts;

public sealed class SearchPostsHandler : IRequestHandler<SearchPostsQuery, Result<SearchPostsResponse>>
{
    private readonly IPostSearchService postSearchService;

    public SearchPostsHandler(IPostSearchService _postSearchService)
    {
        postSearchService = _postSearchService;
    }

    public async Task<Result<SearchPostsResponse>> Handle(SearchPostsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerm))
            return Result<SearchPostsResponse>.Failure("Имя пользователя не может быть пустым");

        var result = await postSearchService.SearchAsync(request.SearchTerm, request.Page, request.PageSize, cancellationToken);
        if(result.IsFailure)
            return Result<SearchPostsResponse>.Failure(result.Error!);

        return result;
    }
}
