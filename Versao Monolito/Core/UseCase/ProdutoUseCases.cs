using Core.Common.Enums;
using Core.Gateway;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UseCase;
public class ProdutoUseCases
{
    public static Produto Cadastrar(string nome, string descricao, decimal preco, ECategoriaProduto categoria, string imageUrl, ProdutoGateway produtoGateway)
    {
        var produto = new Domain.Entities.Produto(Guid.NewGuid(), nome, descricao, preco, categoria, imageUrl);
        var produtoCadastrado = produtoGateway.Cadastrar(nome,descricao,preco,categoria,imageUrl);
        return produtoCadastrado;
    }

    public static Produto? Editar(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto categoria, string imageUrl, ProdutoGateway produtoGateway)
    {
        var produto = new Domain.Entities.Produto(id, nome, descricao, preco, categoria, imageUrl);
        var produtoEditado = produtoGateway.Editar(id, nome, descricao, preco, categoria, imageUrl);
        return produtoEditado;
    }

    public static Produto? Excluir(Guid id, ProdutoGateway produtoGateway)
    {
        var produtoExcluido = produtoGateway.Excluir(id);
        return produtoExcluido;
    }
    public static Produto? BuscarPorId(Guid id, ProdutoGateway produtoGateway)
    {
        var produto = produtoGateway.BuscarPorId(id);
        return produto;
    }
    public static List<Produto> BuscarTodos(ProdutoGateway produtoGateway)
    {
        var produtos = produtoGateway.BuscarTodos();
        return produtos;
    }
    public static List<Produto> BuscarPorCategoria(int categoriaId, ProdutoGateway produtoGateway)
    {
        var produtos = produtoGateway.BuscarPorCategoria(categoriaId);
        return produtos;
    }
}
