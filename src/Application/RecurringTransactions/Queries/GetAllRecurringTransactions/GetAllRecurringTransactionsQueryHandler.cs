using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.RecurringTransactions.Queries.GetAllRecurringTransactions;

public class GetAllRecurringTransactionsQueryHandler : IRequestHandler<GetAllRecurringTransactionsQuery, Result<List<RecurringTransactionDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRecurringTransactionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<RecurringTransactionDto>>> Handle(GetAllRecurringTransactionsQuery request, CancellationToken cancellationToken)
    {
        var recurringTransactions = await _context.RecurringTransactions
            .Where(rt => rt.UserId == request.UserId)
            .OrderBy(rt => rt.NextOccurrence)
            .Select(rt => new RecurringTransactionDto(
                rt.Id,
                rt.Amount,
                rt.TransactionType,
                rt.Frequency,
                rt.NextOccurrence,
                rt.IsActive,
                rt.Account.Name,
                rt.Category != null ? rt.Category.Name : null,
                rt.Description))
            .ToListAsync(cancellationToken);

        return Result.Ok(recurringTransactions);
    }
}