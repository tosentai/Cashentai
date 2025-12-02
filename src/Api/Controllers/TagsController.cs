using Application.Tags.Commands.CreateTag;
using Application.Tags.Commands.UpdateTag;
using Application.Tags.Commands.DeleteTag;
using Application.Tags.Queries.GetTagById;
using Application.Tags.Queries.GetAllTags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ISender _sender;

    public TagsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTag([FromBody] CreateTagCommand command)
    {
        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAllTagsByUser(Guid userId)
    {
        var result = await _sender.Send(new GetAllTagsQuery(userId));
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTagById(Guid id)
    {
        var result = await _sender.Send(new GetTagByIdQuery(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTag(Guid id, [FromBody] UpdateTagCommand command)
    {
        if (id != command.TagId)
            return BadRequest("ID mismatch");

        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTag(Guid id)
    {
        var result = await _sender.Send(new DeleteTagCommand(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return NoContent();
    }
}
