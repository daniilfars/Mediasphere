using Application.Interfaces;
using MediatR;
using Shared.Domain;

namespace Application.Queries.SearchUsers;

public sealed class SearchUsersHandler : IRequestHandler<SearchUsersQuery, Result<SearchUsersResponse>>
{
    private readonly IUserSearchService userSearchService;

    public SearchUsersHandler(IUserSearchService _userSearchService)
    {
        userSearchService = _userSearchService;
    }

    public async Task<Result<SearchUsersResponse>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerm))
            return Result<SearchUsersResponse>.Failure("Имя пользователя не может быть пустым");

        var result = await userSearchService.SearchAsync(request.SearchTerm, request.PageNumber, request.PageSize, cancellationToken);
        if(result.IsFailure)
            return Result<SearchUsersResponse>.Failure(result.Error!);

        return result;
    }
}
