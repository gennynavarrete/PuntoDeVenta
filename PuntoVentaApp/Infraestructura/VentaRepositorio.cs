using Dapper;
using Microsoft.Data.SqlClient;
using PuntoVentaApp.Core;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PuntoVentaApp.Infraestructura
{
    public class VentaRepositorio : IVentaRepositorio
    {
        private readonly string _connectionString;

        public VentaRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async IAsyncEnumerable<Venta> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM ventas WHERE fecha_venta BETWEEN @StartDate AND @EndDate";
                await foreach (var venta in connection.QueryUnbufferedAsync<Venta>(sql, new { StartDate = startDate, EndDate = endDate }))
                {
                    yield return venta;
                }
            }
        }
         
        public async Task<int> CrearVentaAsync(Venta venta, IEnumerable<DetalleVenta> detalles)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var sqlVenta = @"
                            INSERT INTO ventas (folio, total_productos, total_ventas, fecha_venta)
                            OUTPUT INSERTED.id
                            VALUES (@Folio, @TotalProductos, @TotalVentas, @FechaVenta)";

                        var ventaId = await connection.ExecuteScalarAsync<int>(sqlVenta, venta, transaction);

                        var sqlDetalle = @"
                            INSERT INTO detalle_ventas (venta_id, producto_id, producto, precio_unitario, cantidad_producto, total_detalle)
                            VALUES (@VentaId, @ProductoId, @Producto, @PrecioUnitario, @CantidadProducto, @TotalDetalle)";

                        foreach (var detalle in detalles)
                        {
                            detalle.VentaId = ventaId;
                            await connection.ExecuteAsync(sqlDetalle, detalle, transaction);
                        }

                        // Update stock
                        var sqlUpdateStock = "UPDATE productos SET stock = stock - @CantidadProducto WHERE id = @ProductoId";
                        foreach (var detalle in detalles)
                        {
                           await connection.ExecuteAsync(sqlUpdateStock, new { detalle.CantidadProducto, detalle.ProductoId }, transaction); 
                        }

                        transaction.Commit();
                        return ventaId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
