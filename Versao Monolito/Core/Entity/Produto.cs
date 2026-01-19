
using Core.Common.Enums;

namespace Domain.Entities {
    public class Produto {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public decimal Preco { get; private set; }
        public ECategoriaProduto Categoria { get; private set; }
        public string? ImagemUrl { get; private set; }

        public Produto(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto categoria, string? imagemUrl) {
            Validar(nome, descricao, preco, categoria);

            Id = id;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Categoria = categoria;
            ImagemUrl = imagemUrl;
        }

        public Produto(string nome, string descricao, decimal preco, ECategoriaProduto categoria, string? imagemUrl) {
            Validar(nome, descricao, preco, categoria);

            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Categoria = categoria;
            ImagemUrl = imagemUrl;
        }
        public Produto() {

        }

        public Produto(Guid id) {
            Id = id;
        }

        private void Validar(string nome, string descricao, decimal preco, ECategoriaProduto categoria) {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto é obrigatório.");

            if (nome.Length > 100)
                throw new ArgumentException("Nome do produto deve ter no máximo 100 caracteres.");

            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descrição do produto é obrigatória.");

            if (descricao.Length > 500)
                throw new ArgumentException("Descrição deve ter no máximo 500 caracteres.");

            if (preco <= 0)
                throw new ArgumentException("Preço deve ser maior que zero.");

            if (!Enum.IsDefined(typeof(ECategoriaProduto), categoria))
                throw new ArgumentException("Categoria inválida.");
        }
    }
}
