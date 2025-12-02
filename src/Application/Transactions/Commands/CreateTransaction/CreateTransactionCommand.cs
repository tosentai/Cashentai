using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Transactions.Commands.CreateTransaction;

public record CreateTransactionCommand(
    Guid UserId,
    Guid AccountId,
    decimal Amount,
    TransactionType TransactionType,
    DateTime TransactionDate,
    Guid? CategoryId,
    string? Description) : IRequest<Result<Guid>>;