using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.RecurringTransactions.Commands.UpdateRecurringTransaction;

public class UpdateRecurringTransactionCommandHandler : IRequestHandler<UpdateRecurringTransactionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateRecurringTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateRecurringTransactionCommand request, CancellationToken cancellationToken)
    {
        var recurringTransaction = await _context.RecurringTransactions
            .FirstOrDefaultAsync(rt => rt.Id == request.RecurringTransactionId, cancellationToken);

        if (recurringTransaction == null)
        {
            return Result.Fail("Recurring transaction not found");
        }

        recurringTransaction.Update(
            request.Amount,
            request.CategoryId,
            request.Description,
            request.EndDate,
            request.NextOccurrence);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}