using Core.Common.Enums;


namespace Domain.Entities {
    public class Pedido {
        public Guid Id { get; private set; }
        public int NumeroPedido { get; private set; }
        public Guid? ClienteId { get; private set; }
        public Cliente? Cliente { get; private set; }
        public List<ItemPedido> Itens { get; private set; } = new();
        public EStatusPedido Status { get; private set; } = EStatusPedido.Recebido;
        public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;
        public DateTime DataUltimaAtualizacao { get; private set; }


        public Pedido(Guid id,Cliente? cliente, int numeroPedido) {
            Id = id;
            Cliente = cliente;
            ClienteId = cliente?.Id;
            Status = EStatusPedido.AguardandoPagamento;
            NumeroPedido = numeroPedido;
        }

        public void AdicionarItem(Produto produto, int quantidade, string observacao) {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto), "Produto enviado não encontrado.");

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");


            var existente = Itens.FirstOrDefault(i =>
                i.Produto.Id == produto.Id &&
                i.Observacao?.Trim().ToLower() == observacao.Trim().ToLower());

            if (existente != null) {
                existente.AdicionarQuantidade(quantidade);
            }
            else {
                Itens.Add(new ItemPedido(produto,this, quantidade, observacao));
            }
        }

        public decimal CalcularTotal() =>
       Itens.Sum(i => i.CalcularSubtotal());

        public void DefinirCliente(Cliente cliente) {
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            ClienteId = cliente.Id;
        }

        public void AlterarStatus(EStatusPedido novoStatus) {
            Status = novoStatus;
            DataUltimaAtualizacao = DateTime.UtcNow;
        }

        public void IniciarPreparo() {
            if (Status != EStatusPedido.Recebido)
                throw new InvalidOperationException("O pedido não está aguardando preparo.");
            AlterarStatus(EStatusPedido.EmPreparacao);
        }

        public void FinalizarPreparo() {
            if (Status != EStatusPedido.EmPreparacao)
                throw new InvalidOperationException("O pedido não está em preparação.");
            AlterarStatus(EStatusPedido.Pronto);
        }

        public void Entregar() {
            if (Status != EStatusPedido.Pronto)
                throw new InvalidOperationException("O pedido não está pronto para entrega.");
            AlterarStatus(EStatusPedido.Finalizado);
        }

        public bool IcValido() {
            return Itens.Count > 0;
        }
    }
}
