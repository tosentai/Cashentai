using FluentResults;
using MediatR;

namespace Application.Tags.Commands.DeleteTag;

public record DeleteTagCommand(Guid TagId) : IRequest<Result>;