using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Telefone {
    [Key] public int CodTelefone { get; set; }
    public string? Numero { get; set; }
    public int? CodCliente { get; set; }
}
