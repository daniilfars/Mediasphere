using MediatR;

namespace Application.Queries.SearchPosts;

public sealed record SearchPostsResponse(List<PostSearchItem> Posts, int Total, int Page, int PageSize);

public sealed record PostSearchItem(Guid Id, Guid AuthorId, string UserName, string Content, long Likes, long Comments, string? ImageUrl, DateTime CreatedAt);