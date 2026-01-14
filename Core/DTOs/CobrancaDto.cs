using Core.Common.Enums;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs;
public class CobrancaDto
{
    public Guid Id { get; set; }
    public DateTime? DataPagamento { get; set; }
    public Guid PedidoId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public EStatusPagamento Status { get; set; }
}
