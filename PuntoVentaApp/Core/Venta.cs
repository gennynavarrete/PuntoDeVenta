using System;

namespace PuntoVentaApp.Core
{
    public class Venta
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public DateTime FechaVenta { get; set; }
        public int TotalProductos { get; set; }
        public decimal TotalVentas { get; set; }
    }
}
