using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompraController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Compra>>> GetCompras() {
        var Compras = await context.Compras
            .Include(c => c.Cliente)
            .Include(c => c.Produto)
            .Include(c => c.Atendimento)
            .ToListAsync();

        return Ok(Compras);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Compra>> GetCompra(int id) {
        var Compra = await context.Compras.FindAsync(id);
        if (Compra is null) return NotFound();
        return Ok(Compra);
    }

    [HttpPost]
    public async Task<ActionResult<Compra>> PostCompra(Compra compra) {
        var produto = await context.Produtos.FindAsync(compra.ProdId);
        if (produto is null) return NotFound("Produto não encontrado.");
        if ((produto.ProdQtd ?? 0) <= 0) return BadRequest("Produto fora de estoque.");

        produto.ProdQtd--;

        context.Compras.Add(compra);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(GetCompra),
            new { id = compra.CopId },
            compra
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Compra>> PutCompra(int id, Compra Compra) {
        if (id != Compra.CopId) return BadRequest();

        var CompraExistente = await context.Compras.FindAsync(id);
        if (CompraExistente is null) return NotFound();

        CompraExistente.CopDataCompra = Compra.CopDataCompra;
        CompraExistente.CodCliente = Compra.CodCliente;
        CompraExistente.ProdId = Compra.ProdId;
        CompraExistente.AteId = Compra.AteId;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Compra>> DeleteCompra(int id) {
        var Compra = await context.Compras.FindAsync(id);
        if (Compra is null) return NotFound();

        context.Compras.Remove(Compra);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
