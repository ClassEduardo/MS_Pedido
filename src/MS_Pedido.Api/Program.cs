using Microsoft.Extensions.Options;
using MS_Pedido.Application.Interfaces;
using MS_Pedido.Application.UseCase.Pedido;
using MS_Pedido.Infrastructure.Mensageria.Configuracao;
using MS_Pedido.Infrastructure.Mensageria.Interfaces;
using MS_Pedido.Infrastructure.Mensageria.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.Configure<RabbitMqConfiguracao>(
    builder.Configuration.GetSection("RabbitMQ")
);

builder.Services.AddScoped<IRealizarPedido, RealizarPedido>();

builder.Services.AddSingleton<IConnection>(provider =>
{
    var config = provider.GetRequiredService<IOptions<RabbitMqConfiguracao>>().Value;

    var factory = new ConnectionFactory
    {
        HostName = config.HostName,
        Port = config.Port,
        UserName = config.UserName,
        Password = config.Password
    };

    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

builder.Services.AddScoped<IRabbitMqRpcProducer>(provider =>
{
    var connection = provider.GetRequiredService<IConnection>();
    var channel = connection.CreateChannelAsync().GetAwaiter().GetResult();

    var queueDeclareResult = channel.QueueDeclareAsync(
        queue: string.Empty,
        durable: false,
        exclusive: true,
        autoDelete: true,
        arguments: null).GetAwaiter().GetResult();

    return new RabbitMqRpcProducer(channel, queueDeclareResult.QueueName);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.Run();