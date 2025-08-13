using FinancialTracker.Application.Abstractions.Services;
using FinancialTracker.Application.Accounts.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FinancialTracker.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;
    public AccountsController(IAccountService service) => _service = service;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountDto>> GetById(Guid id)
    {
        var acc = await _service.GetAsync(id);
        return acc is null ? NotFound() : Ok(acc);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AccountDto>>> List([FromQuery] string ownerId, [FromQuery] int skip = 0, [FromQuery] int take = 50)
    {
        if (string.IsNullOrWhiteSpace(ownerId)) return BadRequest("ownerId is required.");
        var list = await _service.ListAsync(ownerId, skip, take);
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<AccountDto>> Create([FromBody] CreateAccountRequest req)
    {
        var created = await _service.CreateAsync(req);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AccountDto>> Update(Guid id, [FromBody] UpdateAccountRequest req)
    {
        if (id != req.Id) return BadRequest("Mismatched id.");
        var updated = await _service.UpdateAsync(req);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
