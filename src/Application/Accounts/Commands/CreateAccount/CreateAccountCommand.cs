using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Accounts.Commands.CreateAccount;

public record CreateAccountCommand(
    Guid UserId,
    string Name,
    AccountType AccountType,
    string Currency,
    string? Icon) : IRequest<Result<Guid>>;