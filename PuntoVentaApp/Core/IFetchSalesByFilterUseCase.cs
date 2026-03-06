using System.Collections.Generic;

namespace PuntoVentaApp.Core;

public interface IFetchSalesByFilterUseCase
{
    IAsyncEnumerable<Venta> ExecuteAsync(SaleFilter filter);
}