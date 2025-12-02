using Application.TransactionTags.Commands.AddTagToTransaction;
using Application.TransactionTags.Commands.RemoveTagFromTransaction;
using Application.TransactionTags.Queries.GetTagsByTransaction;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionTagsController : ControllerBase
{
    private readonly ISender _sender;

    public TransactionTagsController(ISender sender)
    {
        _sender = sender;
    }


    [HttpPost]
    public async Task<IActionResult> AddTagToTransaction([FromBody] AddTagToTransactionCommand command)
    {
        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok("Tag added to transaction successfully");
    }


    [HttpDelete]
    public async Task<IActionResult> RemoveTagFromTransaction([FromQuery] Guid transactionId, [FromQuery] Guid tagId)
    {
        var result = await _sender.Send(new RemoveTagFromTransactionCommand(transactionId, tagId));
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok("Tag removed from transaction successfully");
    }

    
    [HttpGet("transaction/{transactionId:guid}")]
    public async Task<IActionResult> GetTagsByTransaction(Guid transactionId)
    {
        var result = await _sender.Send(new GetTagsByTransactionQuery(transactionId));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }
}