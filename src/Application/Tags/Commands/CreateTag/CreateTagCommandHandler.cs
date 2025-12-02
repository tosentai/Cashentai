using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;

namespace Application.Tags.Commands.CreateTag;

public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        var tag = Tag.Create(request.UserId, request.Name, request.Color);

        _context.Tags.Add(tag);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok(tag.Id);
    }
}