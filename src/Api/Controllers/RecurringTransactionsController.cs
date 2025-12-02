using Application.RecurringTransactions.Commands.CreateRecurringTransaction;
using Application.RecurringTransactions.Commands.UpdateRecurringTransaction;
using Application.RecurringTransactions.Commands.DeleteRecurringTransaction;
using Application.RecurringTransactions.Queries.GetRecurringTransactionById;
using Application.RecurringTransactions.Queries.GetAllRecurringTransactions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecurringTransactionsController : ControllerBase
{
    private readonly ISender _sender;

    public RecurringTransactionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRecurringTransaction([FromBody] CreateRecurringTransactionCommand command)
    {
        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAllRecurringTransactionsByUser(Guid userId)
    {
        var result = await _sender.Send(new GetAllRecurringTransactionsQuery(userId));
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRecurringTransactionById(Guid id)
    {
        var result = await _sender.Send(new GetRecurringTransactionByIdQuery(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateRecurringTransaction(Guid id, [FromBody] UpdateRecurringTransactionCommand command)
    {
        if (id != command.RecurringTransactionId)
            return BadRequest("ID mismatch");

        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRecurringTransaction(Guid id)
    {
        var result = await _sender.Send(new DeleteRecurringTransactionCommand(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return NoContent();
    }
}
