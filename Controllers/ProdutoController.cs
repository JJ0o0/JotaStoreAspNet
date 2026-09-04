using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutoController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos() {
        var produtos = await context.Produtos.ToListAsync();
        return Ok(produtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> GetProduto(int id) {
        var produto = await context.Produtos.FindAsync(id);
        if (produto is null) return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> PostProduto(Produto produto) {
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostProduto),
            new { id = produto.ProdId },
            produto
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Produto>> PutProduto(int id, Produto produto) {
        if (id != produto.ProdId) return BadRequest();

        var produtoExistente = await context.Produtos.FindAsync(id);
        if (produtoExistente is null) return NotFound();

        produtoExistente.ProdName = produto.ProdName;
        produtoExistente.ProdDescricao = produto.ProdDescricao;
        produtoExistente.ProdPrecoDeVenda = produto.ProdPrecoDeVenda;
        produtoExistente.ProdQtd = produto.ProdQtd;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Produto>> DeleteProduto(int id) {
        var produto = await context.Produtos.FindAsync(id);
        if (produto is null) return NotFound();

        context.Produtos.Remove(produto);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
