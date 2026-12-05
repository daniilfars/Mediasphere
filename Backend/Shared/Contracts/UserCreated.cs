namespace Shared.Contracts;

public interface UserCreated
{
    Guid Id { get; }
    string UserName { get; }
}
