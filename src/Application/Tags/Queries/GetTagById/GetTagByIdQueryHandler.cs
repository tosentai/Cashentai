using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Tags.Queries.GetTagById;

public class GetTagByIdQueryHandler : IRequestHandler<GetTagByIdQuery, Result<TagDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTagByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TagDto>> Handle(GetTagByIdQuery request, CancellationToken cancellationToken)
    {
        var tag = await _context.Tags
            .Where(t => t.Id == request.TagId)
            .Select(t => new TagDto(t.Id, t.Name, t.Color))
            .FirstOrDefaultAsync(cancellationToken);

        if (tag == null)
        {
            return Result.Fail<TagDto>("Tag not found");
        }

        return Result.Ok(tag);
    }
}