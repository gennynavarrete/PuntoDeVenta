using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace PuntoVentaApp.Core
{
    public interface IProductoRepositorio
    {
        Task<IEnumerable<Producto>> ObtenerTodosAsync();
        Task<Producto> ObtenerPorIdAsync(int id);
        Task ActualizarStockAsync(int id, int stock);
        IAsyncEnumerable<Producto> GetWithStockBelowThresholdAsync(int threshold);
    }
}
