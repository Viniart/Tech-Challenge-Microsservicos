
using Core.Common.Enums;

namespace Infrastructure.Persistence.DbEntities;

    public class Produto {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public ECategoriaProduto Categoria { get; set; }
        public string? ImagemUrl { get; set; }
}
