using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EstoqueController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Estoque>>> GetEstoques() {
        var Estoques = await context.Estoques.ToListAsync();
        return Ok(Estoques);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Estoque>> GetEstoque(int id) {
        var Estoque = await context.Estoques.FindAsync(id);
        if (Estoque is null) return NotFound();
        return Ok(Estoque);
    }

    [HttpPost]
    public async Task<ActionResult<Estoque>> PostEstoque(Estoque Estoque) {
        context.Estoques.Add(Estoque);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostEstoque),
            new { id = Estoque.EstId },
            Estoque
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Estoque>> PutEstoque(int id, Estoque Estoque) {
        if (id != Estoque.ProdId) return BadRequest();

        var EstoqueExistente = await context.Estoques.FindAsync(id);
        if (EstoqueExistente is null) return NotFound();

        EstoqueExistente.EstQuantidade = Estoque.EstQuantidade;
        EstoqueExistente.FucId = Estoque.FucId;
        EstoqueExistente.ProdId = Estoque.ProdId;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Estoque>> DeleteEstoque(int id) {
        var Estoque = await context.Estoques.FindAsync(id);
        if (Estoque is null) return NotFound();

        context.Estoques.Remove(Estoque);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
