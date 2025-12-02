using FluentResults;
using MediatR;

namespace Application.Tags.Queries.GetTagById;

public record GetTagByIdQuery(Guid TagId) : IRequest<Result<TagDto>>;

public record TagDto(
    Guid Id,
    string Name,
    string Color);