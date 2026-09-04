using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;
public class Cliente {
    [Key] public int CodCliente { get; set; }
    public string? Nome { get; set; }
    public int? Cep { get; set; }
    public string? Rua { get; set; }
    public int? NumeroCasa { get; set; }
}
