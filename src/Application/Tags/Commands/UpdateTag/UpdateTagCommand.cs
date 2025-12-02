using FluentResults;
using MediatR;

namespace Application.Tags.Commands.UpdateTag;

public record UpdateTagCommand(
    Guid TagId,
    string Name,
    string Color) : IRequest<Result>;