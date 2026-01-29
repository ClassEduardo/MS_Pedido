using System.Collections.Concurrent;
using System.Text;
using MS_Pedido.Infrastructure.Mensageria.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MS_Pedido.Infrastructure.Mensageria.Services;

public class RabbitMqRpcProducer : IRabbitMqRpcProducer, IDisposable
{
    private readonly IChannel _channel;
    private readonly string _replyQueueName;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<string>> _callbackMapper = new();
    private readonly AsyncEventingBasicConsumer _consumer;

    public RabbitMqRpcProducer(IChannel channel, string replyQueueName)
    {
        _channel = channel;
        _replyQueueName = replyQueueName;

        _consumer = new AsyncEventingBasicConsumer(_channel);
        _consumer.ReceivedAsync += Consumer_ReceivedAsync;

        _channel.BasicConsumeAsync(
            queue: _replyQueueName,
            autoAck: true,
            consumer: _consumer).GetAwaiter().GetResult();
    }

    private Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs ea)
    {
        if (!_callbackMapper.TryRemove(ea.BasicProperties.CorrelationId!, out var tcs))
        {
            return Task.CompletedTask;
        }

        var body = ea.Body.ToArray();
        var response = Encoding.UTF8.GetString(body);
        tcs.TrySetResult(response);

        return Task.CompletedTask;
    }

    public async Task<string> CallAsync(string queueName, string message, TimeSpan? timeout = null)
    {

        var correlationId = Guid.NewGuid().ToString();
        var tcs = new TaskCompletionSource<string>();

        _callbackMapper.TryAdd(correlationId, tcs);

        var props = new BasicProperties
        {
            CorrelationId = correlationId,
            ReplyTo = _replyQueueName
        };

        var messageBytes = Encoding.UTF8.GetBytes(message);

        await _channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: queueName,
            mandatory: true,
            basicProperties: props,
            body: messageBytes
        );

        using var cts = new CancellationTokenSource(timeout.Value);
        cts.Token.Register(() =>
            {
                _callbackMapper.TryRemove(correlationId, out _);
                tcs.TrySetCanceled();
            }
        );

        return await tcs.Task;
    }

    public void Dispose()
    {
        _channel?.Dispose();
    }
}