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
public class ProdutoPresenter
{
    public static RetornoPadrao<ProdutoResponse> ToResponse(Produto produto)
    {
        var produtoResponse = produto != null ? new ProdutoResponse
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = EnumFunctions.GetDisplayName(produto.Categoria),
            ImagemUrl = produto.ImagemUrl
        } : null;
        return new RetornoPadrao<ProdutoResponse>(produtoResponse);
    }

    public static RetornoListaPadrao<ProdutoResponse> ToResponse(List<Produto> produtos)
    {
        var produtosResponse = produtos.Select(p => new ProdutoResponse
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Categoria = EnumFunctions.GetDisplayName(p.Categoria),
            ImagemUrl = p.ImagemUrl
        }).ToList();
        return new RetornoListaPadrao<ProdutoResponse>(produtosResponse);
    }
}
