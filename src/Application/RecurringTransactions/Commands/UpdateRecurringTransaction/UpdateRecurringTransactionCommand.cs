using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Commands.UpdateRecurringTransaction;

public record UpdateRecurringTransactionCommand(
    Guid RecurringTransactionId,
    decimal Amount,
    Guid? CategoryId,
    string? Description,
    DateTime? EndDate,
    DateTime NextOccurrence) : IRequest<Result>;