using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amarillo.Domain.Entidades
{       
    //constructor de la tabla productos
    public class Producto
    {
        public int Id { get; set; }
        //el .empty significa que al crearse se crea como una cade vacía, evitando el null
        public string? Referencia { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public bool Activo { get; set; }
        //se usa para la concurrencia en la base de datos, cuando un registr se modifica mas de una vez por diferentes personas, lanza una alerta
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        //Relación: un Producto pertenece a una Categoria(FK)
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        // Relación: un Producto puede aparecer en muchos DetallePedido (1:N)
        public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

        // Relación 1:1 con Inventario (si usas shared key)
        public Inventario? Inventario { get; set; }

        // Relación N:N con Proveedor a través de la entidad puente ProveedorProducto
        public ICollection<ProveedorProducto> Proveedores { get; set; } = new List<ProveedorProducto>();
    }
}

