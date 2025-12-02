using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Commands.DeleteRecurringTransaction;

public record DeleteRecurringTransactionCommand(Guid RecurringTransactionId) : IRequest<Result>;