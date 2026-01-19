using Core.Common.Enums;
using Core.Common.Interface;
using Core.Interfaces;

using Infrastructure.Persistence.DataSouce;
using Infrastructure.Persistence.DbContexts;


using System.Text.Json;

public class WebhookProcessorService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebhookProcessorService> _logger;
    private readonly IWebhookQueue _webhookQueue;

    public WebhookProcessorService(
        IServiceProvider serviceProvider,
        IHttpClientFactory httpClientFactory,
        ILogger<WebhookProcessorService> logger,
        IWebhookQueue webhookQueue) 
    {
        _serviceProvider = serviceProvider;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _webhookQueue = webhookQueue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando processamento assíncrono de webhooks...");

        while (!stoppingToken.IsCancellationRequested)
        {
            var payload = await _webhookQueue.DequeueAsync(stoppingToken);

            try
            {
                await ProcessarWebhookAsync(payload, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar webhook.");
            }
        }
    }

    private async Task ProcessarWebhookAsync(string payload, CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var _context = scope.ServiceProvider.GetRequiredService<ChallengeDbContext>();

        var mercadoPagoService = scope.ServiceProvider.GetRequiredService<IMercadoPagoService>();

        using var document = JsonDocument.Parse(payload);
        var root = document.RootElement;

        if (root.TryGetProperty("data", out var dataElement) &&
            dataElement.TryGetProperty("id", out var idElement))
        {
            string idPagamento = idElement.ToString(); 
            var pedido =  await mercadoPagoService.ConsultarPagamentoValido(idPagamento, cancellationToken);

            if (pedido.ProcessadoSucesso)
            {
                var pedidoController = new Core.Controllers.PedidoController(new DataSouce(_context));
                var cobrancaController = new Core.Controllers.CobrancaController(new DataSouce(_context));


                var pedidoAtualizado = pedidoController.AtualizarStatus(pedido.PedidoId.Value, EStatusPedido.Recebido);
                var cobranca = cobrancaController.ObterPorPedidoId(pedido.PedidoId.Value);
                var cobrancaAtualizada = cobrancaController.ConfirmarPagamento(cobranca.Dados.Id, pedido.DataPagamento.Value);
            }
        }
        else
        {
            _logger.LogWarning("Webhook recebido sem campo 'data.id'. Payload: {Payload}", payload);
        }
    }
}
