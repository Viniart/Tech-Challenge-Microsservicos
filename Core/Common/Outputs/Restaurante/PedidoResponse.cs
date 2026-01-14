using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Common.Outputs.Restaurante;
public class PedidoResponse
{
    public Guid Id { get;  set; }
    public string CpfCliente { get; set; }
    public string Status { get; set; }
    public List<ItemPedidoResponse> ItensPedido { get; set; }
    public decimal TotalPedido { get; set; }
    public int NumeroPedido { get; set; }
}
