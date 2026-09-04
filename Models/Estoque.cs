using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Estoque {
    [Key] public int EstId { get; set; }
    public int? EstQuantidade { get; set; }
    public int? FucId { get; set; }
    public int? ProdId { get; set; }
}
