using PuntoVentaApp.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PuntoVentaApp.Aplicacion
{
    public class VentaServicio
    {
        private readonly IVentaRepositorio _ventaRepositorio;
        private readonly IProductoRepositorio _productoRepositorio;

        public VentaServicio(IVentaRepositorio ventaRepositorio, IProductoRepositorio productoRepositorio)
        {
            _ventaRepositorio = ventaRepositorio;
            _productoRepositorio = productoRepositorio;
        }

        public async Task<IEnumerable<Producto>> ObtenerProductosAsync()
        {
            return await _productoRepositorio.ObtenerTodosAsync();
        }

        public async Task<Producto> ObtenerProductoPorIdAsync(int id)
        {
            return await _productoRepositorio.ObtenerPorIdAsync(id);
        }

        public async Task<(int Id, string Folio)> ProcesarVentaAsync(List<(Producto producto, int cantidad)> items)
        {
            if (items == null || !items.Any())
                throw new ArgumentException("La venta no puede estar vacía.");

            var folio = GenerarFolio();
            var venta = new Venta
            {
                Folio = folio,
                Fecha_venta = DateTime.Now,
                TotalProductos = items.Sum(i => i.cantidad),
                Total_ventas = items.Sum(i => i.producto.Precio * i.cantidad)
            };

            var detalles = items.Select(i => new DetalleVenta
            {
                ProductoId = i.producto.Id,
                Producto = i.producto.Nombre,
                PrecioUnitario = i.producto.Precio,
                CantidadProducto = i.cantidad,
                TotalDetalle = i.producto.Precio * i.cantidad
            }).ToList();

            var id = await _ventaRepositorio.CrearVentaAsync(venta, detalles);
            return (id, folio);
        }

        private string GenerarFolio()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(); 
        }
    }
}
