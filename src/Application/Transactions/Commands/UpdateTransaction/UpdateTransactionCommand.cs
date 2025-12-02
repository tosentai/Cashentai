using FluentResults;
using MediatR;

namespace Application.Transactions.Commands.UpdateTransaction;

public record UpdateTransactionCommand(
    Guid TransactionId,
    decimal Amount,
    Guid? CategoryId,
    string? Description,
    DateTime TransactionDate) : IRequest<Result>;