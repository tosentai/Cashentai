using FluentResults;
using MediatR;

namespace Application.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDto>>;

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    DateTime CreatedAt);