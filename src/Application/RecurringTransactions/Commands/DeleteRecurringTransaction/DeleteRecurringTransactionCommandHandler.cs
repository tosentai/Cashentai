using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.RecurringTransactions.Commands.DeleteRecurringTransaction;

public class DeleteRecurringTransactionCommandHandler : IRequestHandler<DeleteRecurringTransactionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteRecurringTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteRecurringTransactionCommand request, CancellationToken cancellationToken)
    {
        var recurringTransaction = await _context.RecurringTransactions
            .FirstOrDefaultAsync(rt => rt.Id == request.RecurringTransactionId, cancellationToken);

        if (recurringTransaction == null)
        {
            return Result.Fail("Recurring transaction not found");
        }

        _context.RecurringTransactions.Remove(recurringTransaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}