using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.TransactionTags.Commands.RemoveTagFromTransaction;

public class RemoveTagFromTransactionCommandHandler : IRequestHandler<RemoveTagFromTransactionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public RemoveTagFromTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RemoveTagFromTransactionCommand request, CancellationToken cancellationToken)
    {
        var transactionTag = await _context.TransactionTags
            .FirstOrDefaultAsync(
                tt => tt.TransactionId == request.TransactionId && tt.TagId == request.TagId, 
                cancellationToken);

        if (transactionTag == null)
        {
            return Result.Fail("Tag is not attached to this transaction");
        }

        _context.TransactionTags.Remove(transactionTag);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}