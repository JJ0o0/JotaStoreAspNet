using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FuncionarioController(ApplicationDbContext context) : ControllerBase {
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios() {
        var Funcionarios = await context.Funcionarios.ToListAsync();
        return Ok(Funcionarios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Funcionario>> GetFuncionario(int id) {
        var Funcionario = await context.Funcionarios.FindAsync(id);
        if (Funcionario is null) return NotFound();
        return Ok(Funcionario);
    }

    [HttpPost]
    public async Task<ActionResult<Funcionario>> PostFuncionario(Funcionario Funcionario) {
        context.Funcionarios.Add(Funcionario);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            nameof(PostFuncionario),
            new { id = Funcionario.FucId },
            Funcionario
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Funcionario>> PutFuncionario(int id, Funcionario Funcionario) {
        if (id != Funcionario.FucId) return BadRequest();

        var FuncionarioExistente = await context.Funcionarios.FindAsync(id);
        if (FuncionarioExistente is null) return NotFound();

        FuncionarioExistente.FucNome = Funcionario.FucNome;
        FuncionarioExistente.FucSalario = Funcionario.FucSalario;
        FuncionarioExistente.FucCargo = Funcionario.FucCargo;
        FuncionarioExistente.FucDataContratacao = Funcionario.FucDataContratacao;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Funcionario>> DeleteFuncionario(int id) {
        var Funcionario = await context.Funcionarios.FindAsync(id);
        if (Funcionario is null) return NotFound();

        context.Funcionarios.Remove(Funcionario);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
