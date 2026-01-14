using Core.Common.DefautResuts;
using Core.Common.Enums;
using Core.Common.Inputs;
using Core.Common.Outputs.Restaurante;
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
public class PedidoController(IDataSource _dataSource)
{
    public RetornoPadrao<PedidoResponse> Cadastrar(CadastrarPedidoInput input)
    {
        var pedido = PedidoUseCases.CadastrarPedido(input.Cpf, input.Itens, new PedidoGateway(_dataSource), new ClienteGateway(_dataSource), new ProdutoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }

    public RetornoListaPadrao<PedidoResponse> BuscarTodos()
    {
        var pedidos = PedidoUseCases.BuscarTodosPedidos(new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedidos);
    }

    public RetornoPadrao<PedidoResponse> BuscarPorId(Guid id)
    {
        var pedido = PedidoUseCases.BuscarPedidoPorId(id, new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }

    public RetornoPadrao<PedidoResponse> AtualizarStatus(Guid id, EStatusPedido statusPedido)
    {
        var pedido = PedidoUseCases.AtualizarStatusPedido(id, statusPedido, new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }

    public RetornoPadrao<PedidoResponse> IniciarPreparoPedido(Guid pedidoId)
    {
        var pedido = PedidoUseCases.IniciarPreparoPedido(pedidoId, new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }

    public RetornoPadrao<PedidoResponse> FinalizarPreparoPedido(Guid pedidoId)
    {
        var pedido = PedidoUseCases.FinalizarPreparoPedido(pedidoId, new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }

    public RetornoPadrao<PedidoResponse> EntregarPedido(Guid pedidoId)
    {
        var pedido = PedidoUseCases.EntregarPedido(pedidoId, new PedidoGateway(_dataSource));
        return PedidoPresenter.ToResponse(pedido);
    }
}
