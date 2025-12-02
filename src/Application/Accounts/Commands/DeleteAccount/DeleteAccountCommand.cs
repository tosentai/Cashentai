using FluentResults;
using MediatR;

namespace Application.Accounts.Commands.DeleteAccount;

public record DeleteAccountCommand(Guid AccountId) : IRequest<Result>;