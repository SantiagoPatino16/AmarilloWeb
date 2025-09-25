using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Domain.Entidades
{
    public class Categoria
    {
        public int Id { get; set; }                      
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        // Relación: una categoría tiene muchos productos (1:N)
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
