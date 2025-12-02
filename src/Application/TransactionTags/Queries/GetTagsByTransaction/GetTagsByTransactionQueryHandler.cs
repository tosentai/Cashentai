using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.TransactionTags.Queries.GetTagsByTransaction;

public class GetTagsByTransactionQueryHandler : IRequestHandler<GetTagsByTransactionQuery, Result<List<TagDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetTagsByTransactionQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<TagDto>>> Handle(GetTagsByTransactionQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId, cancellationToken);

        if (transaction == null)
        {
            return Result.Fail<List<TagDto>>("Transaction not found");
        }

        var tags = await _context.TransactionTags
            .Where(tt => tt.TransactionId == request.TransactionId)
            .Select(tt => new TagDto(
                tt.Tag.Id,
                tt.Tag.Name,
                tt.Tag.Color))
            .ToListAsync(cancellationToken);

        return Result.Ok(tags);
    }
}