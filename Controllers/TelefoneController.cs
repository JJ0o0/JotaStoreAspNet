using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TelefoneController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Telefone>>> GetTelefones() {
        var Telefones = await context.Telefones.ToListAsync();
        return Ok(Telefones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Telefone>> GetTelefone(int id) {
        var Telefone = await context.Telefones.FindAsync(id);
        if (Telefone is null) return NotFound();
        return Ok(Telefone);
    }

    [HttpPost]
    public async Task<ActionResult<Telefone>> PostTelefone(Telefone Telefone) {
        context.Telefones.Add(Telefone);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostTelefone),
            new { id = Telefone.CodTelefone },
            Telefone
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Telefone>> PutTelefone(int id, Telefone Telefone) {
        if (id != Telefone.CodTelefone) return BadRequest();

        var TelefoneExistente = await context.Telefones.FindAsync(id);
        if (TelefoneExistente is null) return NotFound();

        TelefoneExistente.CodCliente = Telefone.CodCliente;
        TelefoneExistente.Numero = Telefone.Numero;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Telefone>> DeleteTelefone(int id) {
        var Telefone = await context.Telefones.FindAsync(id);
        if (Telefone is null) return NotFound();

        context.Telefones.Remove(Telefone);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
