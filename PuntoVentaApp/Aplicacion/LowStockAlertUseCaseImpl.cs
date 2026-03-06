using System.Collections.Generic;
using System.Threading.Tasks;
using PuntoVentaApp.Core;

namespace PuntoVentaApp.Aplicacion;

/// <summary>
/// Implementación de la lógica de alerta de stock bajo.
/// </summary>
public class LowStockAlertUseCaseImpl(IProductoRepositorio productoRepositorio) : ILowStockAlertUseCase
{
    public IAsyncEnumerable<Producto> ExecuteAsync(int threshold)
    {
        // ERROR CORREGIDO: La implementación anterior cargaba todos los productos en memoria,
        // lo cual es muy ineficiente.
        //
        // SOLUCIÓN: Se delega el filtrado directamente a la capa de persistencia.
        // Esto requiere que el repositorio implemente un método optimizado que
        // ejecute la consulta con un `WHERE Stock <= @threshold`.
        //
        // ACCIÓN REQUERIDA (en la capa de Infraestructura):
        // 1. Añadir a `IProductoRepositorio`:
        //    IAsyncEnumerable<Producto> GetWithStockBelowThresholdAsync(int threshold);
        //
        // 2. Implementar en `ProductoRepositorio.cs` con una consulta SQL como:
        //    "SELECT * FROM Productos WHERE Stock <= @threshold;"
        //    y usar `yield return` para mantener el streaming eficiente.
        return productoRepositorio.GetWithStockBelowThresholdAsync(threshold);
    }
}