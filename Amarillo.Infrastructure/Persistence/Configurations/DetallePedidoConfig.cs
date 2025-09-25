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
    public class DetallePedidoConfig : IEntityTypeConfiguration<DetallePedido>
    {
        public void Configure(EntityTypeBuilder<DetallePedido> builder)
        {
            builder.HasKey(dp => dp.Id);

            // Propiedades
            builder.Property(dp => dp.Cantidad)
                   .IsRequired();

            builder.Property(dp => dp.PrecioUnitario)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(dp => dp.Subtotal)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            // Relación con Pedido (N:1)
            builder.HasOne(dp => dp.Pedido)
                   .WithMany(p => p.DetallesPedido)  // Pedido tiene ICollection<DetallePedido>
                   .HasForeignKey(dp => dp.PedidoId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relación con Producto (N:1)
            builder.HasOne(dp => dp.Producto)
                   .WithMany(p => p.DetallesPedido)  // Producto tiene ICollection<DetallePedido>
                   .HasForeignKey(dp => dp.ProductoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
