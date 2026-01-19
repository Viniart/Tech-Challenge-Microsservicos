using Core.Common.Enums;
using Core.Entity;
using Core.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Gateway;
public class CobrancaGateway(IDataSource dataSource)
{
    public Cobranca Cadastrar(Guid pedidoId, string qrCode)
    {
        var cobranca = dataSource.CadastrarCobranca(pedidoId, qrCode);
        return new Cobranca(cobranca.Id, cobranca.DataPagamento, cobranca.PedidoId, cobranca.QrCode, cobranca.Status);
    }

    public Cobranca AtualizarStatus(Guid cobrancaId, EStatusPagamento status)
    {
        var cobrancaAtualizada = dataSource.AtualizarStatusCobranca(cobrancaId, status);
        return new Cobranca(cobrancaAtualizada.Id, cobrancaAtualizada.DataPagamento, cobrancaAtualizada.PedidoId, cobrancaAtualizada.QrCode, cobrancaAtualizada.Status);
    }

    public Cobranca? ObterPorId(Guid cobrancaId)
    {
        var cobranca = dataSource.BuscarCobrancaPorId(cobrancaId);
        return cobranca is null? null : new Cobranca(cobranca.Id, cobranca.DataPagamento, cobranca.PedidoId, cobranca.QrCode, cobranca.Status);
    }

    public Cobranca? ObterPorPedidoId(Guid pedidoId)
    {
        var cobranca = dataSource.BuscarCobrancaPorPedidoId(pedidoId);
        return cobranca is null ? null : new Cobranca(cobranca.Id, cobranca.DataPagamento, cobranca.PedidoId, cobranca.QrCode, cobranca.Status);
    }

    public Cobranca ConfirmarPagamento(Guid cobrancaId, DateTime dataPagamento)
    {
        var cobrancaAtualizada = dataSource.ConfirmarPagamentoCobranca(cobrancaId, dataPagamento);
        return new Cobranca(cobrancaAtualizada.Id, cobrancaAtualizada.DataPagamento, cobrancaAtualizada.PedidoId, cobrancaAtualizada.QrCode, cobrancaAtualizada.Status);
    }
}
