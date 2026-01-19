using Core.Common.Enums;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs;
public class PedidoDto
{
    public Guid Id { get;  set; }
    public int NumeroPedido { get;  set; }
    public Guid? ClienteId { get;  set; }
    public ClienteDto? Cliente { get;  set; }
    public List<ItemPedidoDto> Itens { get;  set; } = new();
    public EStatusPedido Status { get;  set; } = EStatusPedido.Recebido;
    public DateTime DataCriacao { get;  set; } = DateTime.UtcNow;
    public DateTime DataUltimaAtualizacao { get;  set; }
}
