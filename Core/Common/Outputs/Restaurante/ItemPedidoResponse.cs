using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Common.Outputs.Restaurante;
public class ItemPedidoResponse
{
    public Guid ProdutoId { get; set; }
    public string ProdutoNome { get; set; }
    public int Quantidade { get; set; }
    public string Observacao { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal SubTotal { get; set; }
    public ItemPedidoResponse(Guid produtoId, string produtoNome, int quantidade, string observacao,decimal precoUnitario ,decimal subTotal)
    {
        ProdutoId = produtoId;
        ProdutoNome = produtoNome;
        Quantidade = quantidade;
        Observacao = observacao;
        PrecoUnitario = precoUnitario;
        SubTotal = subTotal;
    }
}
