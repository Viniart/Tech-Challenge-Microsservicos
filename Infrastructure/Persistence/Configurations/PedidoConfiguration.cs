
using Infrastructure.Persistence.DbEntities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {            
            builder.HasKey(e => e.Id);

            builder.Property(p => p.NumeroPedido)
                .ValueGeneratedOnAdd() 
                .IsRequired();

            builder.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
            
            builder.Property(e => e.DataCriacao)
                .IsRequired();

            builder.Property(e => e.DataUltimaAtualizacao)
                .IsRequired();


            //Relacionamentos
            builder.HasOne(p => p.Cliente)
                   .WithMany()
                   .HasForeignKey(p => p.ClienteId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Itens)
                   .WithOne(p => p.Pedido)
                   .HasForeignKey(p => p.PedidoId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}