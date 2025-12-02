using FluentResults;
using MediatR;

namespace Application.Tags.Queries.GetAllTags;

public record GetAllTagsQuery(Guid UserId) : IRequest<Result<List<TagDto>>>;

public record TagDto(
    Guid Id,
    string Name,
    string Color);