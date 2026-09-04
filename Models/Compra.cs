using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Compra {
    [Key] public int CopId { get; set; }
    public DateTime? CopDataCompra { get; set; }

    public int? CodCliente { get; set; }
    public int? ProdId { get; set; }
    public int? AteId { get; set; }

    public Cliente? Cliente { get; set; }
    public Produto? Produto { get; set; }
    public Atendimento? Atendimento { get; set; }
}
