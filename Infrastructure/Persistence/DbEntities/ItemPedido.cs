namespace Infrastructure.Persistence.DbEntities
{
    public class ItemPedido {
        public Guid Id { get; set; }
        public Guid ProdutoId { get; set; }
        public Produto Produto { get; set; }
        public Guid PedidoId { get; set; }
        public Pedido Pedido { get; set; }
        public int Quantidade { get; set; }
        public string Observacao { get; set; }
    }
}
