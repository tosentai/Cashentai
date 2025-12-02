using FluentResults;
using MediatR;

namespace Application.Transactions.Commands.DeleteTransaction;

public record DeleteTransactionCommand(Guid TransactionId) : IRequest<Result>;