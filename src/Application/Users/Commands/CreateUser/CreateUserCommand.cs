using FluentResults;
using MediatR;

namespace Application.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Email,
    string Password,
    string FullName) : IRequest<Result<Guid>>;