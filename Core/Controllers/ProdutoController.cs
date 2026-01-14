using Core.Common.DefautResuts;
using Core.Common.Enums;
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
public class ProdutoController(IDataSource _dataSource)
{
    public RetornoPadrao<ProdutoResponse> cadastrarProduto(string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl)
    {
        var produto = ProdutoUseCases.Cadastrar(nome, descricao, preco, Categoria, imageUrl, new ProdutoGateway(_dataSource));
        return ProdutoPresenter.ToResponse(produto);
    }

    public RetornoPadrao<ProdutoResponse> editarProduto(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl)
    {
        var produto = ProdutoUseCases.Editar(id, nome, descricao, preco, Categoria, imageUrl,new ProdutoGateway(_dataSource));
        return ProdutoPresenter.ToResponse(produto);
    }

    public RetornoPadrao<ProdutoResponse> excluirProduto(Guid id)
    {
        var produto = ProdutoUseCases.Excluir(id, new ProdutoGateway(_dataSource));
        return ProdutoPresenter.ToResponse(produto);
    }

    public RetornoPadrao<ProdutoResponse> buscarPorId(Guid id)
    {
        var produto = ProdutoUseCases.BuscarPorId(id, new ProdutoGateway(_dataSource));
        return ProdutoPresenter.ToResponse(produto);
    }

    public RetornoListaPadrao<ProdutoResponse> buscarTodos()
    {
        var produtos = ProdutoUseCases.BuscarTodos(new ProdutoGateway(_dataSource));
        return  ProdutoPresenter.ToResponse(produtos);
    }

    public RetornoListaPadrao<ProdutoResponse> buscarPorCategoria(int categoriaId)
    {
        var produtos = ProdutoUseCases.BuscarPorCategoria(categoriaId, new ProdutoGateway(_dataSource));
        return ProdutoPresenter.ToResponse(produtos);
    }
}
