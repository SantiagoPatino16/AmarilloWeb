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
    public class CategoriaConfig: IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            //crea la primary key 
            builder.HasKey(c => c.Id);
            //asigna las propiedades del atributo
            builder.Property(c => c.Nombre)
                   .HasMaxLength(100)
                   .IsRequired();
            builder.HasIndex(c => c.Nombre)
                   .IsUnique();
            builder.Property(c => c.Descripcion)
                   .HasMaxLength(500);

            // Relación 1:N con Productos
            builder.HasMany(c => c.Productos)
                   .WithOne(p => p.Categoria)  // un Producto pertenece a una Categoria
                   .HasForeignKey(p => p.CategoriaId) // FK en Producto
                   .OnDelete(DeleteBehavior.Restrict); 

        }
    }
    
    
}
