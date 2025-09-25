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
    //clase para configurar la entidad Producto
    public class ProductoConfig : IEntityTypeConfiguration<Producto>
    {
        //método para configurar la entidad Producto
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            //crea la primary key 
            builder.HasKey(p => p.Id);

            //asigna las propiedades del atributo
            builder.Property(p => p.Referencia)
                   .HasMaxLength(64)
                   .IsRequired();

            builder.HasIndex(p => p.Referencia)
                   .IsUnique();

            builder.Property(p => p.Nombre)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(p => p.Descripcion)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(p => p.Precio)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Stock)
                .IsRequired();

            builder.Property(p => p.ImagenUrl)
                .HasMaxLength(500); 
           
            builder.Property(p => p.Activo)
                   .HasDefaultValue(true); 
           
            builder.Property(p => p.RowVersion)
                   .IsRowVersion();

            // Relación Producto (1) -> Inventario (1)
            builder.HasOne(p => p.Categoria)
            //significa que en la clase Categoria hay una colección (ICollection<Producto>) que representa todos los productos que pertenecen a esa categoría.
            .WithMany(c => c.Productos)
            //Especifica qué propiedad en Producto actúa como la clave foránea (FK).
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

            // Relación Producto (1) -> Inventario (1)
            builder.HasOne(p => p.Inventario)
                .WithOne(i => i.Producto)
                .HasForeignKey<Inventario>(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Cascade); // si eliminas un producto, se elimina inventario


            // Relación Producto (1) -> DetallePedido (N)
            builder.HasMany(p => p.DetallesPedido)
                .WithOne(dp => dp.Producto)
                .HasForeignKey(dp => dp.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Producto (N) <-> (N) Proveedor mediante tabla puente
            builder.HasMany(p => p.Proveedores)
                .WithOne(pp => pp.Producto)
                .HasForeignKey(pp => pp.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

        }


    }
}

