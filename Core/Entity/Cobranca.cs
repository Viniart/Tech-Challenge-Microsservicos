using Core.Common.Enums;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity;
public class Cobranca
{
    public Guid Id { get; private set; }
    public DateTime? DataPagamento { get; private set; }
    public Guid PedidoId { get; private set; }
    public string QrCode { get; private set; } = string.Empty;
    public EStatusPagamento Status { get; set; }

    public Cobranca(Guid id, DateTime? dataPagamento, Guid pedidoId, string qrCode, EStatusPagamento status)
    {
        Id = id;
        DataPagamento = dataPagamento;
        PedidoId = pedidoId;
        QrCode = qrCode;
        Status = status;

        Validar();
    }

    public void atualizarStatus(EStatusPagamento novoStatus)
    {
        if (!Enum.IsDefined(typeof(EStatusPagamento), novoStatus))
            throw new ArgumentException("Status inválido.", nameof(novoStatus));
        Status = novoStatus;
    }

    public void ConfirmarPagamento(DateTime dataPagamento)
    {
        if (dataPagamento == default)
            throw new ArgumentException("Data de pagamento inválida.", nameof(dataPagamento));
        DataPagamento = dataPagamento;
        atualizarStatus(EStatusPagamento.Aprovado);
    }

    private void Validar()
    {
        if (string.IsNullOrWhiteSpace(QrCode))
            throw new ArgumentException("QR Code não pode ser vazio.", nameof(QrCode));
    }
}
