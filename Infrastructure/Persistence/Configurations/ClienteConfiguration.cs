
using Infrastructure.Persistence.DbEntities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Cpf)
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(e => e.Cpf)
                .IsUnique();
           
            builder.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.Email)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.DataCadastro)
                .IsRequired();
        }
    }
}