using Application.Interfaces;
using Domain;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts;

namespace Application.Consumers;

public class KeycloakRegisterConsumer : IConsumer<KeycloakRegister>
{
    private readonly IUserDbContext _db;

    public KeycloakRegisterConsumer(IUserDbContext db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<KeycloakRegister> context)
    {
        context.Message.Details.TryGetValue("username", out var userName);
        Guid id = context.Message.UserId;

        var userExists = await _db.Users.AnyAsync(u => u.Id == id, context.CancellationToken);

        if (userExists)
            return;

        var result = User.Create(id, userName!);
        if (result.IsFailure)
            return;

        _db.Users.Add(result.Value!);

        await context.Publish<UserCreated>(new { Id = result.Value!.Id, UserName = result.Value!.UserName}, context.CancellationToken);

        await _db.SaveChangesAsync(context.CancellationToken);
    }
}
