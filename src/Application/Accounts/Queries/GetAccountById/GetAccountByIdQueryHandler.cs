using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Accounts.Queries.GetAccountById;

public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, Result<AccountDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAccountByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AccountDto>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var account = await _context.Accounts
            .Where(a => a.Id == request.AccountId)
            .Select(a => new AccountDto(
                a.Id,
                a.Name,
                a.AccountType,
                a.Balance,
                a.Currency,
                a.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (account == null)
        {
            return Result.Fail<AccountDto>("Account not found");
        }

        return Result.Ok(account);
    }
}