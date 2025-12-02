using FluentResults;
using MediatR;

namespace Application.Tags.Commands.CreateTag;

public record CreateTagCommand(
    Guid UserId,
    string Name,
    string Color) : IRequest<Result<Guid>>;