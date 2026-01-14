using Core.Common.Enums;
using Core.DTOs;
using Core.Interfaces;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Gateway;
public class PedidoGateway(IDataSource dataSource)
{
    public Pedido CadastrarPedido(Guid clienteId, List<ItemPedido> itens)
    {
        var pedido = dataSource.CadastrarPedido(clienteId, itens.Select(i => new ItemPedidoDto
        {
            ProdutoId = i.Produto.Id,
            Quantidade = i.Quantidade,
            Observacao = i.Observacao,
        }).ToList());

        var cliente  = pedido.Cliente is not null ? new Cliente(pedido.Cliente.Id, pedido.Cliente.Nome, pedido.Cliente.Email, pedido.Cliente.Cpf) : null;
        var PedidoCriado = new Pedido(pedido.Id,cliente, pedido.NumeroPedido);
        foreach (var item in pedido.Itens)
        {
            PedidoCriado.AdicionarItem(new Produto(item.Produto.Id,item.Produto.Nome,item.Produto.Descricao,item.Produto.Preco, item.Produto.Categoria, item.Produto.ImagemUrl), item.Quantidade, item.Observacao);
        }

        return PedidoCriado;
    }

    public List<Pedido> BuscarTodosPedidos()
    {
        var pedidos = dataSource.BuscarTodosPedidos();
        return pedidos.Select(p => 
        {
            var cliente = p.Cliente is not null ? new Cliente(p.Cliente.Id, p.Cliente.Nome, p.Cliente.Email, p.Cliente.Cpf) : null;
            var pedido = new Pedido(p.Id,cliente,p.NumeroPedido);
            pedido.DefinirCliente(cliente);
            pedido.AlterarStatus(p.Status);
            foreach (var item in p.Itens)
            {
                pedido.AdicionarItem(new Produto(item.Produto.Id, item.Produto.Nome, item.Produto.Descricao, item.Produto.Preco, item.Produto.Categoria, item.Produto.ImagemUrl), item.Quantidade, item.Observacao);
            }
            return pedido;
        }).ToList();
    }

    public Pedido? BuscarPedidoPorId(Guid id)
    {
        var pedido = dataSource.BuscarPedidoPorId(id);
        if (pedido == null) return null;
        var cliente = pedido.Cliente is not null ?  new Cliente(pedido.Cliente.Id, pedido.Cliente.Nome, pedido.Cliente.Email, pedido.Cliente.Cpf) : null;
        var PedidoEncontrado = new Pedido(pedido.Id,cliente,pedido.NumeroPedido);
        PedidoEncontrado.AlterarStatus(pedido.Status);
        foreach (var item in pedido.Itens)
        {
            PedidoEncontrado.AdicionarItem(new Produto(item.Produto.Id, item.Produto.Nome, item.Produto.Descricao, item.Produto.Preco, item.Produto.Categoria, item.Produto.ImagemUrl), item.Quantidade, item.Observacao);
        }
        return PedidoEncontrado;
    }

    public Pedido? AtualizarStatusPedido(Guid id, EStatusPedido status)
    {
        var pedidoAtualizado = dataSource.AtualizarStatusPedido(id, status);
        if (pedidoAtualizado == null) return null;
        var cliente = pedidoAtualizado.Cliente is not null ? new Cliente(pedidoAtualizado.Cliente.Id, pedidoAtualizado.Cliente.Nome, pedidoAtualizado.Cliente.Email, pedidoAtualizado.Cliente.Cpf) : null;
        var Pedido = new Pedido(pedidoAtualizado.Id, cliente,pedidoAtualizado.NumeroPedido);
        Pedido.AlterarStatus(status);
        foreach (var item in pedidoAtualizado.Itens)
        {
            Pedido.AdicionarItem(new Produto(item.Produto.Id, item.Produto.Nome, item.Produto.Descricao, item.Produto.Preco, item.Produto.Categoria, item.Produto.ImagemUrl), item.Quantidade, item.Observacao);
        }
        return Pedido;
    }
}
