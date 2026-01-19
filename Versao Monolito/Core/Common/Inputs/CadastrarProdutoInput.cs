using Core.Common.Enums;

using System.ComponentModel;

namespace Core.Common.Inputs
{
    /// <summary>
    /// Input para cadastrar um novo produto.
    /// Exemplo:
    /// {
    ///   "nome": "X-Burguer",
    ///   "descricao": "Hambúrguer com queijo, alface e tomate",
    ///   "preco": 19.90,
    ///   "categoria": 1,
    ///   "imagemUrl": "https://exemplo.com/imagens/xburguer.png"
    /// }
    /// </summary>
    public class CadastrarProdutoInput
    {
        /// <summary>
        /// Nome do produto.
        /// Exemplo: "X-Burguer"
        /// </summary>
        [DefaultValue("X-Burguer")]
        public string Nome { get; set; }

        /// <summary>
        /// Descrição do produto.
        /// Exemplo: "Hambúrguer com queijo, alface e tomate"
        /// </summary>
        [DefaultValue("Hambúrguer com queijo, alface e tomate")]
        public string Descricao { get; set; }

        /// <summary>
        /// Preço do produto.
        /// Exemplo: 19.90
        /// </summary>
        [DefaultValue(19.90)]
        public decimal Preco { get; set; }

        /// <summary>
        /// Categoria do produto (enum).
        /// Exemplo: 1 (Lanche), 2 (Acompanhamento), 3 (Bebida) ,4 (Sobremesa)
        /// </summary>
        [DefaultValue(1)]
        public ECategoriaProduto Categoria { get; set; }

        /// <summary>
        /// URL da imagem do produto (opcional).
        /// Exemplo: "https://exemplo.com/imagens/xburguer.png"
        /// </summary>
        [DefaultValue("https://exemplo.com/imagens/xburguer.png")]
        public string? ImagemUrl { get; set; }
    }
}
