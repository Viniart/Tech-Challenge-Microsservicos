using Core.Common.Enums;
using Core.Entity;
using Core.Gateway;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UseCase;
public class CobrancaUseCases
{
    public static Cobranca Cadastrar(Guid pedidoId, string qrCode, CobrancaGateway cobrancaGateway)
    {
        if (string.IsNullOrWhiteSpace(qrCode))
            throw new ArgumentException("QR Code não pode ser vazio.", nameof(qrCode));
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("Pedido ID não pode ser vazio.", nameof(pedidoId));

        var cobranca = new Cobranca(Guid.NewGuid(), null, pedidoId, qrCode, EStatusPagamento.Pendente);
        var cobrancaCriada = cobrancaGateway.Cadastrar(pedidoId, qrCode);
        return cobrancaCriada;
    }

    public static Cobranca ConfirmaPagamento(Guid cobrancaId, DateTime dataPagamento, CobrancaGateway cobrancaGateway)
    {
        if (cobrancaId == Guid.Empty)
            throw new ArgumentException("Cobranca ID não pode ser vazio.", nameof(cobrancaId));
        if (dataPagamento == default)
            throw new ArgumentException("Data de pagamento inválida.", nameof(dataPagamento));
        var cobrancaExistente = cobrancaGateway.ObterPorId(cobrancaId);
        if (cobrancaExistente == null)
            throw new KeyNotFoundException("Cobrança não encontrada.");

        var cobranca = new Cobranca(cobrancaExistente.Id, dataPagamento, cobrancaExistente.PedidoId, cobrancaExistente.QrCode, EStatusPagamento.Aprovado);
        cobranca.ConfirmarPagamento(dataPagamento);
        var cobrancaAtualizada = cobrancaGateway.ConfirmarPagamento(cobrancaId, dataPagamento);
        return cobrancaAtualizada;
    }

    public static Cobranca AtualizarStatus(Guid cobrancaId, EStatusPagamento status, CobrancaGateway cobrancaGateway)
    {
        if (cobrancaId == Guid.Empty)
            throw new ArgumentException("Cobranca ID não pode ser vazio.", nameof(cobrancaId));
        if (!Enum.IsDefined(typeof(EStatusPagamento), status))
            throw new ArgumentException("Status inválido.", nameof(status));

        var cobrancaExistente = cobrancaGateway.ObterPorId(cobrancaId);
        if (cobrancaExistente == null)
            throw new KeyNotFoundException("Cobrança não encontrada.");

        var cobranca = new Cobranca(cobrancaExistente.Id, cobrancaExistente.DataPagamento, cobrancaExistente.PedidoId, cobrancaExistente.QrCode, status);
        cobranca.atualizarStatus(status);


        var cobrancaAtualizada = cobrancaGateway.AtualizarStatus(cobrancaId, status);
        return cobrancaAtualizada;
    }

    public static Cobranca? ObterPorId(Guid cobrancaId, CobrancaGateway cobrancaGateway)
    {
        if (cobrancaId == Guid.Empty)
            throw new ArgumentException("Cobranca ID não pode ser vazio.", nameof(cobrancaId));
        return cobrancaGateway.ObterPorId(cobrancaId);
    }

    public static Cobranca? ObterPorPedidoId(Guid pedidoId, CobrancaGateway cobrancaGateway)
    {
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("Pedido ID não pode ser vazio.", nameof(pedidoId));
        return cobrancaGateway.ObterPorPedidoId(pedidoId);
    }
}
