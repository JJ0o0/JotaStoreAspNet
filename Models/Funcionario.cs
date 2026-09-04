using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Funcionario {
    [Key] public int FucId { get; set; }
    public string? FucNome { get; set; }
    public double? FucSalario { get; set; }
    public string? FucCargo { get; set; }
    public DateTime? FucDataContratacao { get; set; }
}
