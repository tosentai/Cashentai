using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.RecurringTransactions.Queries.GetAllRecurringTransactions;

public record GetAllRecurringTransactionsQuery(Guid UserId) : IRequest<Result<List<RecurringTransactionDto>>>;

public record RecurringTransactionDto(
    Guid Id,
    decimal Amount,
    TransactionType TransactionType,
    RecurrenceFrequency Frequency,
    DateTime NextOccurrence,
    bool IsActive,
    string AccountName,
    string? CategoryName,
    string? Description);