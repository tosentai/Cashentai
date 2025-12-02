using FluentResults;
using MediatR;

namespace Application.TransactionTags.Commands.AddTagToTransaction;

public record AddTagToTransactionCommand(
    Guid TransactionId,
    Guid TagId) : IRequest<Result>;