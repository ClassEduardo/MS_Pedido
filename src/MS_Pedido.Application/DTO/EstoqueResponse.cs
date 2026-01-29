namespace MS_Pedido.Application.DTO;

public class EstoqueResponse
{
    public bool Sucesso { get; set; }
    public int ProdutoId { get; set; }
    public int QuantidadeReservada { get; set; }
    public int EstoqueDisponivel { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}