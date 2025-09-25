using Microsoft.EntityFrameworkCore;
using Amarillo.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Infrastructure.Persistence
{
    //se hereda de DbContext que es la clase base para trabajar con Entity Framework Core
    public class AmarilloDbContext : DbContext
    {

        //Constructor que recibe opciones de configuración para el contexto
        public AmarilloDbContext(DbContextOptions<AmarilloDbContext> options) : base(options)
        {
        }

        //Propiedad DbSet que representa las tablas en la base de datos
        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Pedido> Pedidos { get; set; } = null!;




        //Método que se utiliza para configurar el modelo de datos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Llama al método base para asegurarse de que cualquier configuración predeterminada se aplique
            base.OnModelCreating(modelBuilder);


            //Aplica automáticamente todas las configuraciones que implementen IEntityTypeConfiguration<T>
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AmarilloDbContext).Assembly);
        }
    }
}


/*quedamos hasta las 2 primeras entidades y sus configuraciones, instanciamos en el dbconttext, esas dos,
falta terminar las otras entidades, hacer la migracion y testear la conexion con la base de datos */
