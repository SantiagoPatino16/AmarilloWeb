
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
    class PedidoConfig : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.HasKey(p => p.Id);

            // Propiedades
            builder.Property(p => p.Fecha)
                   .IsRequired();

            builder.Property(p => p.Total)
                   .HasColumnType("decimal(18,2)")   
                   .IsRequired();

            // Relación con Cliente (N:1)
            builder.HasOne(p => p.Cliente)
                   .WithMany(c => c.Pedidos)
                   .HasForeignKey(p => p.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relación con DetallesPedido (1:N)
            builder.HasMany(p => p.DetallesPedido)
                   .WithOne(dp => dp.Pedido)
                   .HasForeignKey(dp => dp.PedidoId)
                   .OnDelete(DeleteBehavior.Cascade);




        }

    }
}
