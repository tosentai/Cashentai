using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Transactions.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, Result<TransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TransactionDto>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .Where(t => t.Id == request.TransactionId)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (transaction == null)
        {
            return Result.Fail<TransactionDto>("Transaction not found");
        }

        return Result.Ok(transaction);
    }
}