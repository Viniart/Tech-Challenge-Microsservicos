
using Infrastructure.Persistence.DbEntities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(e => e.Preco)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(e => e.Categoria) // Enum
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(e => e.ImagemUrl)
                .HasMaxLength(2048)
                .IsRequired(false);

        }
    }
}