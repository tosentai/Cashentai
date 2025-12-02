using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandHandler : IRequestHandler<CreateTransactionCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken);

        if (account == null)
        {
            return Result.Fail<Guid>("Account not found");
        }

        var transaction = Transaction.Create(
            request.UserId,
            request.AccountId,
            request.Amount,
            request.TransactionType,
            request.TransactionDate,
            request.CategoryId,
            request.Description);

        _context.Transactions.Add(transaction);

        var balanceChange = request.TransactionType == Domain.Enums.TransactionType.Income 
            ? request.Amount 
            : -request.Amount;
        
        account.UpdateBalance(balanceChange);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok(transaction.Id);
    }
}