using Application.Accounts.Commands.CreateAccount;
using Application.Accounts.Commands.UpdateAccount;
using Application.Accounts.Commands.DeleteAccount;
using Application.Accounts.Queries.GetAccountById;
using Application.Accounts.Queries.GetAllAccounts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly ISender _sender;

    public AccountsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command)
    {
        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAllAccountsByUser(Guid userId)
    {
        var result = await _sender.Send(new GetAllAccountsQuery(userId));
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAccountById(Guid id)
    {
        var result = await _sender.Send(new GetAccountByIdQuery(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] UpdateAccountCommand command)
    {
        if (id != command.AccountId)
            return BadRequest("ID mismatch");

        var result = await _sender.Send(command);
        
        if (result.IsFailed)
            return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAccount(Guid id)
    {
        var result = await _sender.Send(new DeleteAccountCommand(id));
        
        if (result.IsFailed)
            return NotFound(result.Errors);

        return NoContent();
    }
}
