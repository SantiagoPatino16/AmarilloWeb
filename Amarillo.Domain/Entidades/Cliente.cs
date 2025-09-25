using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Domain.Entidades
{
    public class Cliente
    {
        public int Id { get; set; }                    
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Direccion { get; set; }

        // Relación: un Cliente puede tener muchos Pedidos (1:N)
        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
