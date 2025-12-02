using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Transactions.Queries.GetAllTransactions;

public record GetAllTransactionsQuery(Guid UserId) : IRequest<Result<List<TransactionDto>>>;

public record TransactionDto(
    Guid Id,
    decimal Amount,
    TransactionType TransactionType,
    DateTime TransactionDate,
    string? Description,
    string AccountName,
    string? CategoryName,
    List<TransactionTagDto> Tags);

public record TransactionTagDto(
    Guid TagId,
    string TagName,
    string TagColor);