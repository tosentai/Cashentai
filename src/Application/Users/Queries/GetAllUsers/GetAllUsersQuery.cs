using FluentResults;
using MediatR;

namespace Application.Users.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<Result<List<UserDto>>>;

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    DateTime CreatedAt);