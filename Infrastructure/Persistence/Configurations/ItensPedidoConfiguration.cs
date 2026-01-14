
using Infrastructure.Persistence.DbEntities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
    {
        public void Configure(EntityTypeBuilder<ItemPedido> builder)
        {            
            builder.HasKey(e => e.Id);

            builder.Property(ip => ip.Observacao)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(ip => ip.Quantidade)
                .IsRequired();

            // Relacionamentos
            builder.HasOne(ip => ip.Produto) 
                   .WithMany()
                   .HasForeignKey(ip => ip.ProdutoId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ip => ip.Pedido)
                   .WithMany()
                   .HasForeignKey(ip => ip.PedidoId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}