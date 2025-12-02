using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Queries.GetRecurringTransactionById;

public record GetRecurringTransactionByIdQuery(Guid RecurringTransactionId) : IRequest<Result<RecurringTransactionDto>>;

public record RecurringTransactionDto(
    Guid Id,
    decimal Amount,
    TransactionType TransactionType,
    RecurrenceFrequency Frequency,
    DateTime NextOccurrence,
    bool IsActive,
    string AccountName,
    string? CategoryName);