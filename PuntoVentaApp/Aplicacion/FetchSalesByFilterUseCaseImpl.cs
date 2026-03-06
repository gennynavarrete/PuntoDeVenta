using System.Collections.Generic;
using PuntoVentaApp.Core;

namespace PuntoVentaApp.Aplicacion;

public class FetchSalesByFilterUseCaseImpl(IVentaRepositorio ventaRepositorio) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Venta> ExecuteAsync(SaleFilter filter)
    {
        // La lógica de negocio es delegar la consulta al repositorio de persistencia.
        return ventaRepositorio.GetByDateRangeAsync(filter.StartDate, filter.EndDate);
    }
}