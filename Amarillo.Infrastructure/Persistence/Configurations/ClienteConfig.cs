using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Amarillo.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Infrastructure.Persistence.Configurations
{
    class ClienteConfig : IEntityTypeConfiguration<Cliente>

    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.HasKey(c => c.Id);

            // Propiedades
            builder.Property(c => c.Nombre)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c => c.Telefono)
                   .HasMaxLength(20);

            builder.Property(c => c.Direccion)
                   .HasMaxLength(300);

            // Relación 1:N con Pedidos
            builder.HasMany(c => c.Pedidos)
                   .WithOne(p => p.Cliente)
                   .HasForeignKey(p => p.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);
        }  
    }
}
