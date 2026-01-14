using Core.Common.DefautResuts;
using Core.Common.Enums;
using Core.Common.Outputs.Restaurante;
using Core.Entity;
using Core.Gateway;
using Core.Interfaces;
using Core.Presenters;
using Core.UseCase;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Controllers;
public class CobrancaController(IDataSource _dataSource)
{
    public RetornoPadrao<CobrancaResponse> Cadastrar(Guid pedidoId, string qrCode)
    {
        var cobranca = CobrancaUseCases.Cadastrar(pedidoId,qrCode, new CobrancaGateway(_dataSource));
        return CobrancaPresenter.ToResponse(cobranca);
    }

    public RetornoPadrao<CobrancaResponse> AtualizarStatus(Guid cobrancaId, EStatusPagamento status)
    {
        var cobranca = CobrancaUseCases.AtualizarStatus(cobrancaId, status, new CobrancaGateway(_dataSource));
        return CobrancaPresenter.ToResponse(cobranca);
    }

    public RetornoPadrao<CobrancaResponse?> ObterPorId(Guid cobrancaId)
    {
        var cobranca = CobrancaUseCases.ObterPorId(cobrancaId, new CobrancaGateway(_dataSource));
        return CobrancaPresenter.ToResponse(cobranca);
    }

    public RetornoPadrao<CobrancaResponse?> ObterPorPedidoId(Guid pedidoId)
    {
        var cobranca = CobrancaUseCases.ObterPorPedidoId(pedidoId, new CobrancaGateway(_dataSource));
        return CobrancaPresenter.ToResponse(cobranca);
    }

    public RetornoPadrao<CobrancaResponse> ConfirmarPagamento(Guid cobrancaId, DateTime dataPagamento)
    {
        var cobranca = CobrancaUseCases.ConfirmaPagamento(cobrancaId, dataPagamento, new CobrancaGateway(_dataSource));
        return CobrancaPresenter.ToResponse(cobranca);
    }
}
