using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs;
public class ItemPedidoDto
{
    public Guid Id { get; set; }
    public Guid ProdutoId { get; set; }
    public ProdutoDto Produto { get; set; }
    public Guid PedidoId { get; set; }
    public int Quantidade { get; set; }
    public string Observacao { get; set; }
}
