using Core.Common.DefautResuts;
using Core.Common.Functions;
using Core.Common.Outputs.Restaurante;
using Core.Entity;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Presenters;
public class CobrancaPresenter 
{
    public static RetornoPadrao<CobrancaResponse> ToResponse(Cobranca cobranca)
    {
        var cobrancaResponse = cobranca != null ? new CobrancaResponse
        {
            Id = cobranca.Id,
            DataPagamento = cobranca.DataPagamento,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = EnumFunctions.GetDisplayName(cobranca.Status)
        } : null;
        return new RetornoPadrao<CobrancaResponse>(cobrancaResponse);
    }

    public static RetornoListaPadrao<CobrancaResponse> ToResponse(List<Cobranca> cobranca)
    {
        var cobrancaResponse = cobranca.Select(c => new CobrancaResponse
        {
            Id = c.Id,
            DataPagamento = c.DataPagamento,
            PedidoId = c.PedidoId,
            QrCode = c.QrCode,
            Status = EnumFunctions.GetDisplayName(c.Status)
        }).ToList();
        return new RetornoListaPadrao<CobrancaResponse>(cobrancaResponse);
    }
}
