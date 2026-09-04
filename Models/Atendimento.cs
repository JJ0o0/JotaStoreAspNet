using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Atendimento {
    [Key] public int AteId { get; set; }
    public DateTime? DataAtendimento { get; set; }
    public int? CodCliente { get; set; }
    public int? FucId { get; set; }
}
