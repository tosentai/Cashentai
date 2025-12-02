using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Commands.CreateRecurringTransaction;

public record CreateRecurringTransactionCommand(
    Guid UserId,
    Guid AccountId,
    decimal Amount,
    TransactionType TransactionType,
    RecurrenceFrequency Frequency,
    DateTime StartDate,
    DateTime NextOccurrence,
    Guid? CategoryId,
    string? Description,
    DateTime? EndDate) : IRequest<Result<Guid>>;