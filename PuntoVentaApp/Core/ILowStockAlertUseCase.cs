using System.Collections.Generic;

namespace PuntoVentaApp.Core;

/// <summary>
/// Define el caso de uso para identificar productos con stock crítico.
/// </summary>
public interface ILowStockAlertUseCase
{
    // Retorna un flujo asíncrono de productos cuyo stock es menor o igual al umbral.
    IAsyncEnumerable<Producto> ExecuteAsync(int threshold);
}