using RabbitMQ.Client;

namespace MS_Pedido.Infrastructure.Mensageria.Interfaces;

public interface IRabbitMqRpcProducer
{
    Task<string> CallAsync(string queueName, string message, TimeSpan? timeout = null);
}