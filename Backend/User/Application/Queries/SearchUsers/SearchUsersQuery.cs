using MediatR;
using Shared.Domain;
using System.ComponentModel.DataAnnotations;

namespace Application.Queries.SearchUsers;

public sealed record class SearchUsersQuery(string SearchTerm,
    [Range(1, int.MaxValue)] int PageNumber = 1,
    [Range(1, 50)] int PageSize = 10)
    : IRequest<Result<SearchUsersResponse>>;