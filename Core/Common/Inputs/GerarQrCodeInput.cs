using System;
using System.ComponentModel;

namespace Core.Common.Inputs
{
    /// <summary>
    /// Input para gerar QR Code de pagamento.
    /// Exemplo:
    /// {
    ///   "external_reference": "pedido_123",
    ///   "title": "Pedido na hamburgueria",
    ///   "description": "Pedido realizado via aplicativo",
    ///   "notification_url": "https://meusite.com/notificacao",
    ///   "total_amount": 39.80,
    ///   "items": [
    ///     {
    ///       "sku_number": "SKU123",
    ///       "category": "lanche",
    ///       "title": "X-Burguer",
    ///       "description": "Hambúrguer com queijo",
    ///       "unit_price": 19.90,
    ///       "quantity": 2,
    ///       "unit_measure": "unidade",
    ///       "total_amount": 39.80
    ///     }
    ///   ]
    /// }
    /// </summary>
    public class GerarQrCodeInput
    {
        /// <summary>
        /// Referência externa do pedido.
        /// Exemplo: "pedido_123"
        /// </summary>
        [DefaultValue("pedido_123")]
        public string external_reference { get; set; }

        /// <summary>
        /// Título do pedido.
        /// Exemplo: "Pedido na hamburgueria"
        /// </summary>
        [DefaultValue("Pedido na hamburgueria")]
        public string title { get; set; }

        /// <summary>
        /// Descrição do pedido.
        /// Exemplo: "Pedido realizado via totem"
        /// </summary>
        [DefaultValue("Pedido realizado via totem")]
        public string description { get; set; }

        /// <summary>
        /// URL para receber notificações do pagamento.
        /// Exemplo: "https://meusite.com/notificacao"
        /// </summary>
        [DefaultValue("https://meusite.com/notificacao")]
        public string notification_url { get; set; }

        /// <summary>
        /// Valor total do pedido.
        /// Exemplo: 39.80
        /// </summary>
        [DefaultValue(39.80)]
        public decimal total_amount { get; set; }

        /// <summary>
        /// Lista de itens do pedido.
        /// </summary>
        public Item[] items { get; set; }

        /// <summary>
        /// Item do pedido.
        /// </summary>
        public class Item
        {
            /// <summary>
            /// Código SKU do produto.
            /// Exemplo: "SKU123"
            /// </summary>
            [DefaultValue("SKU123")]
            public string sku_number { get; set; }

            /// <summary>
            /// Categoria do item.
            /// Exemplo: "lanche"
            /// </summary>
            [DefaultValue("lanche")]
            public string category { get; set; }

            /// <summary>
            /// Título do item.
            /// Exemplo: "X-Burguer"
            /// </summary>
            [DefaultValue("X-Burguer")]
            public string title { get; set; }

            /// <summary>
            /// Descrição do item.
            /// Exemplo: "Hambúrguer com queijo"
            /// </summary>
            [DefaultValue("Hambúrguer com queijo")]
            public string description { get; set; }

            /// <summary>
            /// Preço unitário do item.
            /// Exemplo: 19.90
            /// </summary>
            [DefaultValue(19.90)]
            public decimal unit_price { get; set; }

            /// <summary>
            /// Quantidade do item.
            /// Exemplo: 2
            /// </summary>
            [DefaultValue(2)]
            public int quantity { get; set; }

            /// <summary>
            /// Unidade de medida.
            /// Exemplo: "unidade"
            /// </summary>
            [DefaultValue("unidade")]
            public string unit_measure { get; set; }

            /// <summary>
            /// Total do item.
            /// Exemplo: 39.80
            /// </summary>
            [DefaultValue(39.80)]
            public decimal total_amount { get; set; }
        }
    }
}
