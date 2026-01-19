using Core.Common.DefautResuts;
using Core.Common.Functions;
using Core.Common.Outputs.Restaurante;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Presenters;
public class PedidoPresenter
{
    public static RetornoPadrao<PedidoResponse> ToResponse(Pedido Pedido)
    {
        var PedidoResponse = Pedido != null ? new PedidoResponse
        {
            Id = Pedido.Id,
            CpfCliente = Pedido.Cliente?.Cpf ?? string.Empty,
            Status = EnumFunctions.GetDisplayName(Pedido.Status),
            ItensPedido = Pedido.Itens.Select(i => new ItemPedidoResponse(i.Produto.Id, i.Produto.Nome, i.Quantidade, i.Observacao, i.Produto.Preco,i.CalcularSubtotal())).ToList(),
            TotalPedido = Pedido.CalcularTotal(),
            NumeroPedido = Pedido.NumeroPedido
        } : null;
        return new RetornoPadrao<PedidoResponse>(PedidoResponse);
    }

    public static RetornoListaPadrao<PedidoResponse> ToResponse(List<Pedido> Pedido)
    {
        var pedidosResponse = Pedido.Select(p => new PedidoResponse
        {
            Id = p.Id,
            CpfCliente = p.Cliente?.Cpf ?? string.Empty,
            Status = EnumFunctions.GetDisplayName(p.Status),
            ItensPedido = p.Itens.Select(i => new ItemPedidoResponse(i.Produto.Id, i.Produto.Nome, i.Quantidade, i.Observacao, i.Produto.Preco, i.CalcularSubtotal())).ToList(),
            TotalPedido = p.CalcularTotal(),
            NumeroPedido = p.NumeroPedido
        }).ToList();
        return new RetornoListaPadrao<PedidoResponse>(pedidosResponse);
    }
}
