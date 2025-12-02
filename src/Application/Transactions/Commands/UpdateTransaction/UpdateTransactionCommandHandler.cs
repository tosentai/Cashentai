using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Transactions.Commands.UpdateTransaction;

public class UpdateTransactionCommandHandler : IRequestHandler<UpdateTransactionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId, cancellationToken);

        if (transaction == null)
        {
            return Result.Fail("Transaction not found");
        }

        var oldAmount = transaction.Amount;
        var balanceChange = transaction.TransactionType == Domain.Enums.TransactionType.Income 
            ? oldAmount 
            : -oldAmount;
        
        transaction.Account.UpdateBalance(-balanceChange);

        transaction.Update(request.Amount, request.CategoryId, request.Description, request.TransactionDate);

        var newBalanceChange = transaction.TransactionType == Domain.Enums.TransactionType.Income 
            ? request.Amount 
            : -request.Amount;
        
        transaction.Account.UpdateBalance(newBalanceChange);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}