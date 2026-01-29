using MS_Pedido.Application.Interfaces;
using MS_Pedido.Infrastructure.Mensageria.Interfaces;

namespace MS_Pedido.Application.UseCase.Pedido;

public class RealizarPedido(
    IRabbitMqRpcProducer rabbitMqRpcProducer
) : IRealizarPedido
{
    private readonly IRabbitMqRpcProducer _rabbitMqRpcProducer = rabbitMqRpcProducer;

    public Task ExecuteAsync()
    {
        throw new NotImplementedException();
    }
}