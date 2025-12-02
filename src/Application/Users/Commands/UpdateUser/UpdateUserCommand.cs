using FluentResults;
using MediatR;

namespace Application.Users.Commands.UpdateUser;

public record UpdateUserCommand(
    Guid UserId,
    string FullName,
    string Email) : IRequest<Result>;