using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Models;

public class Produto {
    [Key] public int ProdId { get; set; }
    public string? ProdName { get; set; }
    public string? ProdDescricao { get; set; }
    public double? ProdPrecoDeVenda { get; set; }
    public int? ProdQtd { get; set; }
}
