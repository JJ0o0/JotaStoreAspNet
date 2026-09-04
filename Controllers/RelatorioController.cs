using Ecommerce.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RelatorioController(ApplicationDbContext context) : ControllerBase {
    [HttpGet("clientes-emails")]
    public async Task<IActionResult> ClientesComEmail() {
        var resultado = await context.Clientes
            .SelectMany(
                cliente => context.Emails
                    .Where(email => email.CodCliente == cliente.CodCliente)
                    .DefaultIfEmpty(),
                (cliente, email) => new {
                    cliente.Nome,
                    Email = email != null
                        ? email.EmailEndereco
                        : null
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("produtos-estoque")]
    public async Task<IActionResult> ProdutosComEstoque() {
        var resultado = await context.Produtos
            .Join(
                context.Estoques,
                produto => produto.ProdId,
                estoque => estoque.ProdId,
                (produto, estoque) => new {
                    produto.ProdName,
                    estoque.EstQuantidade
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("clientes-atendimentos")]
    public async Task<IActionResult> ClientesComAtendimentos() {
        var resultado = await context.Clientes
            .Join(
                context.Atendimentos,
                cliente => cliente.CodCliente,
                atendimento => atendimento.CodCliente,
                (cliente, atendimento) => new {
                    cliente.Nome,
                    cliente.CodCliente,
                    atendimento.DataAtendimento
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("media-salarial")]
    public async Task<IActionResult> MediaSalarial() {
        var media = await context.Funcionarios.AverageAsync(f => f.FucSalario);

        return Ok(new {
            MediaSalarial = media
        });
    }

    // 5. Produtos, preço e estoque
    [HttpGet("produtos-preco-estoque")]
    public async Task<IActionResult> ProdutosPrecoEstoque() {
        var resultado = await context.Produtos
            .Join(
                context.Estoques,
                produto => produto.ProdId,
                estoque => estoque.ProdId,
                (produto, estoque) => new {
                    produto.ProdName,
                    produto.ProdPrecoDeVenda,
                    estoque.EstQuantidade
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("clientes-telefones")]
    public async Task<IActionResult> ClientesComTelefone() {
        var resultado = await context.Clientes
            .SelectMany(
                cliente => context.Telefones
                    .Where(telefone => telefone.CodCliente == cliente.CodCliente)
                    .DefaultIfEmpty(),
                (cliente, telefone) => new {
                    cliente.Nome,
                    Numero = telefone != null
                        ? telefone.Numero
                        : null
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("atendimentos-cliente/{codCliente}")]
    public async Task<IActionResult> AtendimentosDoCliente(int codCliente) {
        var resultado = await context.Atendimentos
            .Join(
                context.Funcionarios,
                atendimento => atendimento.FucId,
                funcionario => funcionario.FucId,
                (atendimento, funcionario) => new {
                    atendimento.AteId,
                    atendimento.DataAtendimento,
                    funcionario.FucNome,
                    atendimento.CodCliente
                })
            .Where(x => x.CodCliente == codCliente)
            .Select(x => new {
                x.AteId,
                x.DataAtendimento,
                x.FucNome
            })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("todos-produtos-estoque")]
    public async Task<IActionResult> TodosProdutosComEstoque() {
        var resultado = await context.Produtos
            .SelectMany(
                produto => context.Estoques
                    .Where(estoque => estoque.ProdId == produto.ProdId)
                    .DefaultIfEmpty(),
                (produto, estoque) => new {
                    produto.ProdName,
                    QuantidadeEmEstoque = estoque != null
                        ? estoque.EstQuantidade ?? 0
                        : 0
                })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("total-gasto-clientes")]
    public async Task<IActionResult> TotalGastoPorCliente() {
        var resultado = await (
            from cliente in context.Clientes
            join atendimento in context.Atendimentos
                on cliente.CodCliente equals atendimento.CodCliente
            join compra in context.Compras
                on atendimento.AteId equals compra.AteId
            join produto in context.Produtos
                on compra.ProdId equals produto.ProdId
            group produto by cliente.Nome into grupo
            select new {
                Nome = grupo.Key,
                TotalGasto = grupo.Sum(p => p.ProdPrecoDeVenda)
            }
        ).ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("produtos-por-funcionario")]
    public async Task<IActionResult> ProdutosPorFuncionario() {
        var resultado = await (
            from funcionario in context.Funcionarios
            join estoque in context.Estoques
                on funcionario.FucId equals estoque.FucId
                into estoques
            from estoque in estoques.DefaultIfEmpty()
            group estoque by funcionario.FucNome into grupo
            select new {
                Nome = grupo.Key,
                NumProdutosEmEstoque = grupo.Count(e => e != null && e.ProdId != null)
            }
        ).ToListAsync();

        return Ok(resultado);
    }
}