using System.Threading.Tasks;

namespace PuntoVentaApp.Core
{
    public interface IVentaRepositorio
    {
        Task<int> CrearVentaAsync(Venta venta, IEnumerable<DetalleVenta> detalles);
    }
}
