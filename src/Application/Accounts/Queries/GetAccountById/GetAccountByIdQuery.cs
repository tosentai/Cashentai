using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Accounts.Queries.GetAccountById;

public record GetAccountByIdQuery(Guid AccountId) : IRequest<Result<AccountDto>>;

public record AccountDto(
    Guid Id,
    string Name,
    AccountType AccountType,
    decimal Balance,
    string Currency,
    bool IsActive);