namespace Domain.Entities {
    public class ItemPedido {
        public Guid Id { get; private set; }
        public Guid ProdutoId { get; private set; }
        public Produto Produto { get; private set; }
        public Guid PedidoId { get; private set; }
        public Pedido Pedido { get; private set; }
        public int Quantidade { get; private set; }
        public string Observacao { get; private set; }

        public ItemPedido(Produto produto,Pedido pedido ,int quantidade, string observacao) {
            Id = Guid.NewGuid();
            Produto = produto;
            Quantidade = quantidade;
            Observacao = observacao;
            ProdutoId = produto.Id;
            Pedido = pedido;
            PedidoId = pedido.Id;
        }

        public void AdicionarQuantidade(int quantidade) {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade de produto inválida. A quantidade tem que ser maior que 0");
            Quantidade += quantidade;
        }

        public decimal CalcularSubtotal() => Produto.Preco * Quantidade;
    }
}
