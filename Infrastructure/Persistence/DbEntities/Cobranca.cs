using Core.Common.Enums;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.DbEntities;
public class Cobranca
{
    public Guid Id { get; set; }
    public DateTime? DataPagamento { get; set; }
    public Guid PedidoId { get; set; }
    public Pedido Pedido { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public EStatusPagamento Status { get; set; }
}
