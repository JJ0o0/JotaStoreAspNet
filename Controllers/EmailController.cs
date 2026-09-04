using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmailController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Email>>> GetEmails() {
        var Emails = await context.Emails.ToListAsync();
        return Ok(Emails);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Email>> GetEmail(int id) {
        var Email = await context.Emails.FindAsync(id);
        if (Email is null) return NotFound();
        return Ok(Email);
    }

    [HttpPost]
    public async Task<ActionResult<Email>> PostEmail(Email Email) {
        context.Emails.Add(Email);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostEmail),
            new { id = Email.CodEmail },
            Email
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Email>> PutEmail(int id, Email Email) {
        if (id != Email.CodEmail) return BadRequest();

        var EmailExistente = await context.Emails.FindAsync(id);
        if (EmailExistente is null) return NotFound();

        EmailExistente.CodCliente = Email.CodCliente;
        EmailExistente.EmailEndereco = Email.EmailEndereco;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Email>> DeleteEmail(int id) {
        var Email = await context.Emails.FindAsync(id);
        if (Email is null)
            return NotFound();

        context.Emails.Remove(Email);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
