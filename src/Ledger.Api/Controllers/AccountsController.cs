using Ledger.Domain;
using Ledger.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Ledger.Api.Controllers;

[ApiController]
[Route("api/v1/accounts")]
public sealed class AccountsController(LedgerDbContext db, TimeProvider clock) : ControllerBase
{
    public sealed record CreateAccountRequest(Guid OwnerId, string Currency, AccountType Type);

    [HttpPost]
    public async Task<IActionResult> Create(CreateAccountRequest req, CancellationToken ct)
    {
        var account = Account.Open(req.OwnerId, req.Currency, req.Type, clock.GetUtcNow());
        db.Accounts.Add(account);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = account.Id }, account);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        await db.Accounts.FindAsync([id], ct) is { } account ? Ok(account) : NotFound();
}