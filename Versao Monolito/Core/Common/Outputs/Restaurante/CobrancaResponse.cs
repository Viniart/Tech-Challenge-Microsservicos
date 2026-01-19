using Core.Common.Enums;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Common.Outputs.Restaurante;
public class CobrancaResponse
{
    public Guid Id { get; set; }
    public DateTime? DataPagamento { get; set; }
    public Guid PedidoId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public string Status { get; set; }
}
