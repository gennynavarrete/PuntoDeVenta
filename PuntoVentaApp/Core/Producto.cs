using System;

namespace PuntoVentaApp.Core
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Sku { get; set; }
        public decimal Precio { get; set; }
        public string? Marca { get; set; }
        public int Stock { get; set; }
    }
}
