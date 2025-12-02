using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.RecurringTransactions.Queries.GetRecurringTransactionById;

public class GetRecurringTransactionByIdQueryHandler : IRequestHandler<GetRecurringTransactionByIdQuery, Result<RecurringTransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRecurringTransactionByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RecurringTransactionDto>> Handle(GetRecurringTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var recurringTransaction = await _context.RecurringTransactions
            .Where(rt => rt.Id == request.RecurringTransactionId)
            .Select(rt => new RecurringTransactionDto(
                rt.Id,
                rt.Amount,
                rt.TransactionType,
                rt.Frequency,
                rt.NextOccurrence,
                rt.IsActive,
                rt.Account.Name,
                rt.Category != null ? rt.Category.Name : null))
            .FirstOrDefaultAsync(cancellationToken);

        if (recurringTransaction == null)
        {
            return Result.Fail<RecurringTransactionDto>("Recurring transaction not found");
        }

        return Result.Ok(recurringTransaction);
    }
}