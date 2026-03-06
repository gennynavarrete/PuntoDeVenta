using System;

namespace PuntoVentaApp.Core;

// Representa una venta completada en el sistema.
public class Venta
{
    public int VentaId { get; set; }
    public string? Folio { get; set; }
    public DateTime Fecha_venta { get; set; }
    public decimal Total { get; set; }
    public decimal TotalProductos { get; set; }
    public decimal Total_ventas { get; set; }
}


