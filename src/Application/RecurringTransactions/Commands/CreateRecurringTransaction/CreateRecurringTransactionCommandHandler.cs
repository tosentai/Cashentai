using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Commands.CreateRecurringTransaction;

public class CreateRecurringTransactionCommandHandler : IRequestHandler<CreateRecurringTransactionCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateRecurringTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateRecurringTransactionCommand request, CancellationToken cancellationToken)
    {
        var recurringTransaction = RecurringTransaction.Create(
            request.UserId,
            request.AccountId,
            request.Amount,
            request.TransactionType,
            request.Frequency,
            request.StartDate,
            request.NextOccurrence,
            request.CategoryId,
            request.Description,
            request.EndDate);

        _context.RecurringTransactions.Add(recurringTransaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok(recurringTransaction.Id);
    }
}