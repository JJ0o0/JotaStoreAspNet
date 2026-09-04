namespace Ecommerce.API.Models;

public class ClienteCadastro {
    public int CodCliente { get; set; }
    public string? Nome { get; set; }
    public int? Cep { get; set; }
    public string? Rua { get; set; }
    public int? NumeroCasa { get; set; }

    public string? Telefone { get; set; }
    public string? Email { get; set; }
}
