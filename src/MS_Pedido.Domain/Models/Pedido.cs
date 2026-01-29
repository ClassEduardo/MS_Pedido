namespace MS_Pedido.Domain.Models;

public class Pedido
{
    public Guid Id { get; set; }
    public string DocumentoCliente { get; set; } = string.Empty;
    public string NomeVendedor { get; set; } = string.Empty;
    
    public List<ItemPedido> Itens { get; set; } = [];
}