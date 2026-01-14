using Core.Common.Enums;
using Core.Common.Inputs;
using Core.Gateway;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UseCase;
public class PedidoUseCases
{
    public static Pedido CadastrarPedido(string cpf, List<ItemPedidoInput> itens, PedidoGateway pedidoGateway, ClienteGateway clienteGateway, ProdutoGateway produtoGateway)
    {
        var cliente = clienteGateway.BuscarPorCpf(cpf);
        if (cliente == null)
        {
            throw new ArgumentException("Cliente não encontrado com o CPF fornecido.");
        }
        var pedido = new Pedido(new Guid(),cliente,1);

        foreach (var item in itens)
        {
            var produto = produtoGateway.BuscarPorId(item.ProdutoId);

            pedido.AdicionarItem(produto, item.Quantidade, item.Observacao);
        }
        var pedidoCadastrado = pedidoGateway.CadastrarPedido(cliente.Id, pedido.Itens);
        return pedidoCadastrado;
    }

    public static List<Pedido> BuscarTodosPedidos(PedidoGateway pedidoGateway)
    {
        return pedidoGateway.BuscarTodosPedidos();
    }

    public static Pedido? BuscarPedidoPorId(Guid id, PedidoGateway pedidoGateway)
    {
        return pedidoGateway.BuscarPedidoPorId(id);
    }

    public static Pedido? AtualizarStatusPedido(Guid id, EStatusPedido statusPedido, PedidoGateway pedidoGateway)
    {
        if (!Enum.IsDefined(typeof(EStatusPedido), statusPedido))
            throw new ArgumentException("Status do pedido inválido.", nameof(statusPedido));

        var pedido = pedidoGateway.BuscarPedidoPorId(id);
        if (pedido == null) return null;

        pedido.AlterarStatus(statusPedido);
        return pedidoGateway.AtualizarStatusPedido(id, statusPedido);
    }

    public static Pedido IniciarPreparoPedido(Guid pedidoId, PedidoGateway pedidoGateway)
    {
        var pedido = pedidoGateway.BuscarPedidoPorId(pedidoId);
        if (pedido == null)
        {
            throw new ArgumentException("Pedido não encontrado.");
        }
        if (pedido.Status != EStatusPedido.Recebido)
        {
            throw new InvalidOperationException("O pedido não está aguardando preparo.");
        }
        pedido.IniciarPreparo();
        var pedidoAtualizado = pedidoGateway.AtualizarStatusPedido(pedidoId, EStatusPedido.EmPreparacao);
        return pedidoAtualizado;
    }

    public static Pedido FinalizarPreparoPedido(Guid pedidoId, PedidoGateway pedidoGateway)
    {
        var pedido = pedidoGateway.BuscarPedidoPorId(pedidoId);
        if (pedido == null)
        {
            throw new ArgumentException("Pedido não encontrado.");
        }
        if (pedido.Status != EStatusPedido.EmPreparacao)
        {
            throw new InvalidOperationException("O pedido não está em preparo.");
        }
        pedido.FinalizarPreparo();
        var pedidoAtualizado = pedidoGateway.AtualizarStatusPedido(pedidoId, EStatusPedido.Pronto);
        return pedidoAtualizado;
    }

    public static Pedido EntregarPedido(Guid pedidoId, PedidoGateway pedidoGateway)
    {
        var pedido = pedidoGateway.BuscarPedidoPorId(pedidoId);
        if (pedido == null)
        {
            throw new ArgumentException("Pedido não encontrado.");
        }
        if (pedido.Status != EStatusPedido.Pronto)
        {
            throw new InvalidOperationException("O pedido não está pronto para entrega.");
        }
        pedido.Entregar();
        var pedidoAtualizado = pedidoGateway.AtualizarStatusPedido(pedidoId, EStatusPedido.Finalizado);
        return pedidoAtualizado;
    }
}
