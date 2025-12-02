using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.TransactionTags.Commands.AddTagToTransaction;

public class AddTagToTransactionCommandHandler : IRequestHandler<AddTagToTransactionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public AddTagToTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(AddTagToTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId, cancellationToken);

        if (transaction == null)
        {
            return Result.Fail("Transaction not found");
        }

        var tag = await _context.Tags
            .FirstOrDefaultAsync(t => t.Id == request.TagId, cancellationToken);

        if (tag == null)
        {
            return Result.Fail("Tag not found");
        }

        var existingLink = await _context.TransactionTags
            .FirstOrDefaultAsync(tt => tt.TransactionId == request.TransactionId && tt.TagId == request.TagId, cancellationToken);

        if (existingLink != null)
        {
            return Result.Fail("Tag is already added to this transaction");
        }

        var transactionTag = TransactionTag.Create(request.TransactionId, request.TagId);
        
        _context.TransactionTags.Add(transactionTag);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}