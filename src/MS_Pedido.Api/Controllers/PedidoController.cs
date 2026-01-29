

using Microsoft.AspNetCore.Mvc;
using MS_Pedido.Application.DTO;
using MS_Pedido.Domain.Models;
using MS_Pedido.Infrastructure.Mensageria.Interfaces;
using Newtonsoft.Json;

namespace MS_Pedido.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PedidoController(
    IRabbitMqRpcProducer rabbitMqRpcProducer
) : Controller
{
    private readonly IRabbitMqRpcProducer _rabbitMqRpcProducer = rabbitMqRpcProducer;

    [HttpGet]
    public async Task<IActionResult> PedidoPost(int numero)
    {
        try
        {
            string resultado = await _rabbitMqRpcProducer.CallAsync("task_queue", numero.ToString());
            return Ok(resultado);
        }
        catch (OperationCanceledException)
        {
            return StatusCode(504, "Timeout ao aguardar resposta do servidor");
        }
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CriarPedido([FromBody] Pedido request)
    {
        try
        {
            var mensagemJson = JsonConvert.SerializeObject(request);

            Console.WriteLine($"[MS_Pedido] Enviando para fila: {mensagemJson}");

            var resposta = await _rabbitMqRpcProducer.CallAsync("task_queue", mensagemJson);

            Console.WriteLine($"[MS_Pedido] Resposta recebida: {resposta}");

            var resultado = JsonConvert.DeserializeObject<EstoqueResponse>(resposta);

            if (resultado?.Sucesso == true)
            {
                return Ok(new 
                { 
                    mensagem = "Pedido criado com sucesso",
                    detalhes = resultado
                });
            }
            else
            {
                return BadRequest(new 
                { 
                    mensagem = "Falha ao criar pedido",
                    detalhes = resultado
                });
            }
        }
        catch (OperationCanceledException)
        {
            return StatusCode(504, new { mensagem = "Timeout ao aguardar resposta do MS_Estoque" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = $"Erro: {ex.Message}" });
        }
    }
}