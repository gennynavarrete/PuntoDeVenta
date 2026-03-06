using Dapper;
using Microsoft.Data.SqlClient;
using PuntoVentaApp.Core;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace PuntoVentaApp.Infraestructura
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly string _connectionString;

        public ProductoRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM productos";
                return await connection.QueryAsync<Producto>(sql);
            }
        }

        public async Task<Producto> ObtenerPorIdAsync(int id)
        {
             using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM productos WHERE id = @Id";
                return (await connection.QueryFirstOrDefaultAsync<Producto>(sql, new { Id = id })) ?? new Producto();
            }
        }

        public async Task ActualizarStockAsync(int id, int stock)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                 var sql = "UPDATE productos SET stock = @Stock WHERE id = @Id";
                 await connection.ExecuteAsync(sql, new { Id = id, Stock = stock });
            }
        }

        public async IAsyncEnumerable<Producto> GetWithStockBelowThresholdAsync(int threshold)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM productos WHERE stock <= @Threshold";
                await foreach (var product in connection.QueryUnbufferedAsync<Producto>(sql, new { Threshold = threshold }))
                {
                    yield return product;
                }
            }
        }
    }
}
