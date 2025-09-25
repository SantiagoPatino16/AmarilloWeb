using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Domain.Entidades
{
    public class Pedido
    {
        public int Id { get; set; }                      
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }

        // Relación: un Pedido pertenece a un Cliente (N:1)
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        // Relación: un Pedido tiene muchos DetallePedido (1:N)
        public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();
    }
}
