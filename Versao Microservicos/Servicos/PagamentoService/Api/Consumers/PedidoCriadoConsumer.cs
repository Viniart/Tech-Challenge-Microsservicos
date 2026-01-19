using MassTransit;
using Compartilhado.Events;
using PagamentoService.Core.UseCases;
using PagamentoService.Core.Interfaces;

namespace PagamentoService.Api.Consumers;

/// <summary>
/// Consumer que processa eventos de pedidos criados e gera pagamentos automaticamente
/// </summary>
public class PedidoCriadoConsumer : IConsumer<PedidoCriadoEvent>
{
    private readonly PagamentoUseCases _pagamentoUseCases;
    private readonly ILogger<PedidoCriadoConsumer> _logger;
    private readonly IPublishEndpoint _publishEndpoint;

    public PedidoCriadoConsumer(
        PagamentoUseCases pagamentoUseCases,
        ILogger<PedidoCriadoConsumer> logger,
        IPublishEndpoint publishEndpoint)
    {
        _pagamentoUseCases = pagamentoUseCases;
        _logger = logger;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<PedidoCriadoEvent> context)
    {
        var evento = context.Message;

        _logger.LogInformation(
            "Processando evento PedidoCriado: PedidoId={PedidoId}, ClienteId={ClienteId}, Valor={Valor}",
            evento.PedidoId,
            evento.ClienteId,
            evento.ValorTotal);

        try
        {
            // Criar pagamento e gerar QR Code
            var pagamento = await _pagamentoUseCases.CriarPagamentoAsync(
                evento.PedidoId,
                evento.ClienteId,
                evento.ValorTotal,
                gerarQrCode: true,
                context.CancellationToken);

            _logger.LogInformation(
                "Pagamento criado com sucesso: PagamentoId={PagamentoId}, QrCode gerado",
                pagamento.Id);

            // TODO: Publicar evento de pagamento criado (se necessário)
            // await _publishEndpoint.Publish(new PagamentoCriadoEvent(...), context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Erro ao processar PedidoCriadoEvent para PedidoId={PedidoId}",
                evento.PedidoId);

            // Em produção, considere:
            // 1. Retry automático via MassTransit
            // 2. Dead letter queue
            // 3. Alertas
            throw; // Re-throw para MassTransit realizar retry
        }
    }
}
