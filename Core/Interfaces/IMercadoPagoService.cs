using Core.Common.Inputs;
using Core.Common.Outputs.MercadoPago;

namespace Core.Interfaces;

public interface IMercadoPagoService
{
    Task<QrCodeResponse?> GerarQrCodeAsync(GerarQrCodeInput input);

    Task<PedidoProcessadoResponse> ConsultarPagamentoValido(string idPagamento, CancellationToken cancellationToken = default);
}
