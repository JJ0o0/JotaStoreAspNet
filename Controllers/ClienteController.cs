using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes() {
        var clientes = await context.Clientes.ToListAsync();
        return Ok(clientes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteCadastro>> GetCliente(int id) {
        var cliente = await context.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        var telefone = await context.Telefones.FirstOrDefaultAsync(t => t.CodCliente == id);
        var email = await context.Emails.FirstOrDefaultAsync(e => e.CodCliente == id);

        var resultado = new ClienteCadastro {
            CodCliente = cliente.CodCliente,
            Nome = cliente.Nome,
            Cep = cliente.Cep,
            Rua = cliente.Rua,
            NumeroCasa = cliente.NumeroCasa,
            Telefone = telefone?.Numero,
            Email = email?.EmailEndereco
        };

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(ClienteCadastro dados) {
        var cliente = new Cliente {
            Nome = dados.Nome,
            Cep = dados.Cep,
            Rua = dados.Rua,
            NumeroCasa = dados.NumeroCasa
        };

        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(dados.Telefone)) {
            var proximoId = await context.Telefones
                .Select(t => (int?)t.CodTelefone)
                .MaxAsync() ?? 0;

            context.Telefones.Add(new Telefone {
                CodTelefone = proximoId + 1,
                Numero = dados.Telefone,
                CodCliente = cliente.CodCliente
            });
        }

        if (!string.IsNullOrWhiteSpace(dados.Email)) {
            var proximoId = await context.Emails
                .Select(e => (int?)e.CodEmail)
                .MaxAsync() ?? 0;

            context.Emails.Add(new Email {
                CodEmail = proximoId + 1,
                EmailEndereco = dados.Email,
                CodCliente = cliente.CodCliente
            });
        }

        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCliente),
            new { id = cliente.CodCliente },
            cliente
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCliente(int id, ClienteCadastro dados) {
        var cliente = await context.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        cliente.Nome = dados.Nome;
        cliente.Cep = dados.Cep;
        cliente.Rua = dados.Rua;
        cliente.NumeroCasa = dados.NumeroCasa;

        var telefone = await context.Telefones.FirstOrDefaultAsync(t => t.CodCliente == id);

        if (string.IsNullOrWhiteSpace(dados.Telefone)) {
            if (telefone is not null) context.Telefones.Remove(telefone);
        } else if (telefone is not null) {
            telefone.Numero = dados.Telefone;
        } else {
            var proximoId = await context.Telefones
                .Select(t => (int?)t.CodTelefone)
                .MaxAsync() ?? 0;

            context.Telefones.Add(new Telefone {
                CodTelefone = proximoId + 1,
                Numero = dados.Telefone,
                CodCliente = id
            });
        }

        var email = await context.Emails.FirstOrDefaultAsync(e => e.CodCliente == id);
        if (string.IsNullOrWhiteSpace(dados.Email)) {
            if (email is not null) context.Emails.Remove(email);
        } else if (email is not null) {
            email.EmailEndereco = dados.Email;
        } else {
            var proximoId = await context.Emails
                .Select(e => (int?)e.CodEmail)
                .MaxAsync() ?? 0;

            context.Emails.Add(new Email {
                CodEmail = proximoId + 1,
                EmailEndereco = dados.Email,
                CodCliente = id
            });
        }

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(int id) {
        var cliente = await context.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        var compras = await context.Compras
            .Where(c => c.CodCliente == id)
            .ToListAsync();

        context.Compras.RemoveRange(compras);
        await context.SaveChangesAsync();

        var atendimentos = await context.Atendimentos
            .Where(a => a.CodCliente == id)
            .ToListAsync();

        context.Atendimentos.RemoveRange(atendimentos);
        await context.SaveChangesAsync();

        var telefones = await context.Telefones
            .Where(t => t.CodCliente == id)
            .ToListAsync();

        context.Telefones.RemoveRange(telefones);
        await context.SaveChangesAsync();

        var emails = await context.Emails
            .Where(e => e.CodCliente == id)
            .ToListAsync();

        context.Emails.RemoveRange(emails);
        await context.SaveChangesAsync();

        context.Clientes.Remove(cliente);
        await context.SaveChangesAsync();

        return NoContent();
    }
}