using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Accounts.Queries.GetAllAccounts;

public record GetAllAccountsQuery(Guid UserId) : IRequest<Result<List<AccountDto>>>;

public record AccountDto(
    Guid Id,
    string Name,
    AccountType AccountType,
    decimal Balance,
    string Currency,
    bool IsActive);