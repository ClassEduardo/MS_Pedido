namespace MS_Pedido.Domain.Models;

public class ItemPedido
{
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}