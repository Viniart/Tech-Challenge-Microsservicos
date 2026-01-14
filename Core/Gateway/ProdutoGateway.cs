using Core.Common.Enums;
using Core.Interfaces;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Gateway;
public class ProdutoGateway(IDataSource dataSource)
{
    public Produto Cadastrar(string nome, string descricao, decimal preco, ECategoriaProduto categoria, string imageUrl)
    {
        var produto = dataSource.CadastrarProduto(nome, descricao, preco, categoria, imageUrl);
        return new Produto(produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.Categoria, produto.ImagemUrl);
    }

    public Produto? Editar(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto categoria, string imageUrl)
    {
        var produto = dataSource.EditarProduto(id, nome, descricao, preco, categoria, imageUrl);
        if (produto == null) return null;
        return new Produto(produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.Categoria, produto.ImagemUrl);
    }

    public Produto? Excluir(Guid id)
    {
        var produto = dataSource.ExcluirProduto(id);
        if (produto == null) return null;
        return new Produto(produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.Categoria, produto.ImagemUrl);
    }

    public Produto? BuscarPorId(Guid id)
    {
        var produto = dataSource.BuscarProdutoPorId(id);
        if (produto == null) return null;
        return new Produto(produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.Categoria, produto.ImagemUrl);
    }

    public List<Produto> BuscarTodos()
    {
        var produtos = dataSource.BuscarTodosProdutos();
        return produtos.Select(p => new Produto(p.Id, p.Nome, p.Descricao, p.Preco, p.Categoria, p.ImagemUrl)).ToList();
    }

    public List<Produto> BuscarPorCategoria(int categoriaId)
    {
        var produtos = dataSource.BuscarProdutosPorCategoria(categoriaId);
        return produtos.Select(p => new Produto(p.Id, p.Nome, p.Descricao, p.Preco, p.Categoria, p.ImagemUrl)).ToList();
    }
}
