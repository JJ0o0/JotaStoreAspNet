using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Email {
    [Key] public int CodEmail { get; set; }
    public string? EmailEndereco { get; set; }
    public int? CodCliente { get; set; }
}
