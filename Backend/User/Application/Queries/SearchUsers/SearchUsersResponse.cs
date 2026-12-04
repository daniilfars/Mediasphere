using MediatR;

namespace Application.Queries.SearchUsers;

public sealed record SearchUsersResponse(List<UserSearchItem> Users, int Total, int Page, int PageSize);

public sealed record UserSearchItem(Guid Id, string UserName);