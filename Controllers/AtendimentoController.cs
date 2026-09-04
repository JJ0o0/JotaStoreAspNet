using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AtendimentoController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Atendimento>>> GetAtendimentos() {
        var Atendimentos = await context.Atendimentos.ToListAsync();
        return Ok(Atendimentos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Atendimento>> GetAtendimento(int id) {
        var Atendimento = await context.Atendimentos.FindAsync(id);
        if (Atendimento is null) return NotFound();
        return Ok(Atendimento);
    }

    [HttpPost]
    public async Task<ActionResult<Atendimento>> PostAtendimento(Atendimento Atendimento) {
        context.Atendimentos.Add(Atendimento);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostAtendimento),
            new { id = Atendimento.AteId },
            Atendimento
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Atendimento>> PutAtendimento(int id, Atendimento Atendimento) {
        if (id != Atendimento.AteId) return BadRequest();

        var AtendimentoExistente = await context.Atendimentos.FindAsync(id);
        if (AtendimentoExistente is null) return NotFound();

        AtendimentoExistente.DataAtendimento = Atendimento.DataAtendimento;
        AtendimentoExistente.CodCliente = Atendimento.CodCliente;
        AtendimentoExistente.FucId = Atendimento.FucId;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Atendimento>> DeleteAtendimento(int id) {
        var Atendimento = await context.Atendimentos.FindAsync(id);
        if (Atendimento is null) return NotFound();

        context.Atendimentos.Remove(Atendimento);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
