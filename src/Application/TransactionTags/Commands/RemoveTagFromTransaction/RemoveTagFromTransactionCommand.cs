using FluentResults;
using MediatR;

namespace Application.TransactionTags.Commands.RemoveTagFromTransaction;

public record RemoveTagFromTransactionCommand(
    Guid TransactionId,
    Guid TagId) : IRequest<Result>;