using Core.Common.Interface;

using Microsoft.AspNetCore.Mvc;

namespace Mercado_Pago.Controllers;

/// <summary>
/// Controller para recebimento de webhooks do Mercado Pago.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class WebhookController : ControllerBase
{
    private readonly IWebhookQueue _webhookQueue;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(IWebhookQueue webhookQueue, ILogger<WebhookController> logger)
    {
        _webhookQueue = webhookQueue;
        _logger = logger;
    }

    /// <summary>
    /// Endpoint para receber notificações (webhooks) do Mercado Pago.
    /// </summary>
    /// <param name="body">
    /// Corpo da requisição enviada pelo Mercado Pago.  
    /// Pode conter campos como:  
    /// {
    ///   "id": "1234567890",
    ///   "topic": "payment",
    ///   "resource": "/v1/payments/1234567890"
    /// }
    /// </param>
    /// <returns>Status 200 OK sempre que o payload for recebido.</returns>
    /// <response code="200">Webhook recebido com sucesso</response>
    [HttpPost("mercadopago")]
    [ProducesResponseType(200)]
    public IActionResult ReceberWebhook([FromBody] object body)
    {
        var json = body.ToString();

        _logger.LogInformation("Webhook recebido: {Payload}", json);

        try
        {
            _webhookQueue.Enqueue(json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enfileirar o webhook.");
        }

        return Ok();
    }
}
