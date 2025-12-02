using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Accounts.Commands.UpdateAccount;

public record UpdateAccountCommand(
    Guid AccountId,
    string Name,
    AccountType AccountType,
    string? Icon) : IRequest<Result>;