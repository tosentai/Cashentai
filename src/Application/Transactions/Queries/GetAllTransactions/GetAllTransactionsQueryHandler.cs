using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Transactions.Queries.GetAllTransactions;

public class GetAllTransactionsQueryHandler : IRequestHandler<GetAllTransactionsQuery, Result<List<TransactionDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTransactionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<TransactionDto>>> Handle(GetAllTransactionsQuery request, CancellationToken cancellationToken)
    {
        var transactions = await _context.Transactions
            .Where(t => t.UserId == request.UserId)
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new TransactionDto(
                t.Id,
                t.Amount,
                t.TransactionType,
                t.TransactionDate,
                t.Description,
                t.Account.Name,
                t.Category != null ? t.Category.Name : null,
                t.TransactionTags.Select(tt => new TransactionTagDto(
                    tt.Tag.Id,
                    tt.Tag.Name,
                    tt.Tag.Color
                )).ToList()))
            .ToListAsync(cancellationToken);

        return Result.Ok(transactions);
    }
}