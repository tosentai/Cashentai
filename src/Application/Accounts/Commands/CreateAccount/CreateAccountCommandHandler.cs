using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;

namespace Application.Accounts.Commands.CreateAccount;

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateAccountCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = Account.Create(
            request.UserId,
            request.Name,
            request.AccountType,
            request.Currency,
            request.Icon);

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok(account.Id);
    }
}