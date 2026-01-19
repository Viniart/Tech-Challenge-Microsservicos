using Core.Common.Enums;

namespace Infrastructure.Persistence.DbEntities;
    public class Pedido {
        public Guid Id { get; set; }
        public int NumeroPedido { get; set; }
        public Guid? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();
        public EStatusPedido Status { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataUltimaAtualizacao { get; set; }
     
}
