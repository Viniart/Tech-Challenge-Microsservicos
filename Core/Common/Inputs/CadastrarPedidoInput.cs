using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Core.Common.Inputs
{
    /// <summary>
    /// Input para cadastrar um pedido.
    /// Exemplo:
    /// {
    ///   "cpf": "04837917844",
    ///   "itens": [
    ///     {
    ///       "produtoId": "b3c9d0d2-1b7f-4f94-a8a7-ef8b3f6f3456",
    ///       "quantidade": 2,
    ///       "observacao": "Sem cebola"
    ///     }
    ///   ]
    /// }
    /// </summary>
    public class CadastrarPedidoInput
    {
        /// <summary>
        /// CPF do cliente (somente números).
        /// Exemplo: "04837917844"
        /// </summary>
        [DefaultValue("04837917844")]
        public string? Cpf { get; set; }

        /// <summary>
        /// Lista de itens do pedido.
        /// </summary>
        public List<ItemPedidoInput> Itens { get; set; } = new();
    }

    /// <summary>
    /// Item de pedido.
    /// </summary>
    public class ItemPedidoInput
    {
        /// <summary>
        /// ID do produto.
        /// Exemplo: "b3c9d0d2-1b7f-4f94-a8a7-ef8b3f6f3456"
        /// </summary>
        [DefaultValue("b3c9d0d2-1b7f-4f94-a8a7-ef8b3f6f3456")]
        public Guid ProdutoId { get; set; }

        /// <summary>
        /// Quantidade do produto.
        /// Exemplo: 2
        /// </summary>
        [DefaultValue(2)]
        public int Quantidade { get; set; }

        /// <summary>
        /// Observações adicionais (ex: sem cebola, pouco gelo).
        /// Exemplo: "Sem cebola"
        /// </summary>
        [DefaultValue("Sem cebola")]
        public string Observacao { get; set; } = string.Empty;
    }
}
