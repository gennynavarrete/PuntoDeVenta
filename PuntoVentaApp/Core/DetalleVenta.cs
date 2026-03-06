using System;

namespace PuntoVentaApp.Core
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public string? Producto { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int CantidadProducto { get; set; }
        public decimal TotalDetalle { get; set; }
    }
}
