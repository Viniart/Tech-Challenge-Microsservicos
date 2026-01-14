namespace Core.Common.Outputs.MercadoPago;

public class PedidoProcessadoResponse
{
    public Guid? PedidoId { get; set; }
    public bool ProcessadoSucesso { get; set; }
    public DateTime? DataPagamento { get; set; }

    public PedidoProcessadoResponse()
    {
        PedidoId = null;
        ProcessadoSucesso = false;
        DataPagamento = null;
    }

    public PedidoProcessadoResponse(Guid? pedidoId, bool processadoSucesso, DateTime dataPagamento)
    {
        PedidoId = pedidoId;
        ProcessadoSucesso = processadoSucesso;
        DataPagamento = dataPagamento;
    }
}
