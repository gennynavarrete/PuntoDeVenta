﻿using Microsoft.Extensions.DependencyInjection;
using PuntoVentaApp.Aplicacion;
using PuntoVentaApp.Core;
using PuntoVentaApp.Infraestructura;
using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Configuración de Inyección de Dependencias
        var serviceProvider = new ServiceCollection()
            //.AddSingleton<string>(_ => "Server=(localdb)\\MSSQLLocalDB;Database=punto_venta_db;Trusted_Connection=True;TrustServerCertificate=True;") //conexión LOCAL
            .AddSingleton<string>(_ => "Server=Demo_utm_NAGD.mssql.somee.com;Database=Demo_utm_NAGD;Persist Security Info=True;User ID=Genny_SQLLogin_1;Password=q3frl9yinx;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0") // conexión con SOMEE
            .AddScoped<IProductoRepositorio, ProductoRepositorio>()
            .AddScoped<ICustomerRepository, CustomerRepository>()
            .AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>()
            .AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>()
            .AddScoped<IVentaRepositorio, VentaRepositorio>()
            .AddScoped<VentaServicio>()
            .BuildServiceProvider();

        // 2. Bucle Principal
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE PUNTO DE VENTA ===");
            Console.WriteLine("1. Realizar Nueva Venta");
            Console.WriteLine("2. Consultar Ventas por Fecha");
            Console.WriteLine("3. Ver Alertas de Stock Bajo");
            Console.WriteLine("4. Registrar Cliente");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            switch (Console.ReadLine())
            {
                case "1":
                    await RealizarVenta(serviceProvider);
                    break;
                case "2":
                    await ConsultarVentas(serviceProvider);
                    break;
                case "3":
                    await VerAlertasStock(serviceProvider);
                    break;
                case "4":
                    await RegistrarCliente(serviceProvider);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static async Task RealizarVenta(IServiceProvider services)
    {
        // Creamos un scope para esta operación, como dicta la arquitectura.
        using var scope = services.CreateScope();
        var ventaServicio = scope.ServiceProvider.GetRequiredService<VentaServicio>();

        try
        {
            Console.Clear();
            // 3. Mostrar Catálogo
            var productos = await ventaServicio.ObtenerProductosAsync();
            Console.WriteLine("\n--- CATÁLOGO DE PRODUCTOS ---");
            Console.WriteLine("{0,-5} {1,-30} {2,-15} {3,-10}", "ID", "NOMBRE", "PRECIO", "STOCK");
            Console.WriteLine(new string('-', 65));
            foreach (var p in productos)
            {
                Console.WriteLine("{0,-5} {1,-30} {2,-15:C2} {3,-10}", p.Id, p.Nombre, p.Precio, p.Stock);
            }

            // 4. Captura de Productos
            var carrito = new List<(Producto producto, int cantidad)>();
            while (true)
            {
                Console.WriteLine("\n--- AGREGAR PRODUCTO ---");
                Console.Write("Ingrese ID del producto (0 para terminar): ");
                
                if (!int.TryParse(Console.ReadLine(), out int id)) continue;
                if (id == 0) break;

                var producto = await ventaServicio.ObtenerProductoPorIdAsync(id);
                if (producto == null) { Console.WriteLine("Error: Producto no encontrado."); continue; }
                if (producto.Stock <= 0) { Console.WriteLine("Error: Producto sin stock."); continue; }

                Console.Write($"Producto: {producto.Nombre}. Stock: {producto.Stock}. Ingrese Cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0) { Console.WriteLine("Error: Cantidad inválida."); continue; }
                if (cantidad > producto.Stock) { Console.WriteLine("Error: Stock insuficiente."); continue; }

                var existingItem = carrito.FirstOrDefault(c => c.producto.Id == producto.Id);
                if (existingItem.producto != null)
                {
                     if (existingItem.cantidad + cantidad > producto.Stock) { Console.WriteLine($"Error: Stock insuficiente (Ya tienes {existingItem.cantidad} en carrito)."); continue; }
                     carrito.Remove(existingItem);
                     carrito.Add((producto, existingItem.cantidad + cantidad));
                }
                else
                {
                    carrito.Add((producto, cantidad));
                }
                Console.WriteLine("Producto agregado al carrito.");
            }

            if (carrito.Any())
            {
                Console.WriteLine("\nProcesando venta...");
                // ERROR CORREGIDO: Se asume que ProcesarVentaAsync devuelve el objeto Venta completo.
                // SOLUCIÓN: Se pasa el objeto Venta completo al ticket para asegurar consistencia de datos.
                var resultado = await ventaServicio.ProcesarVentaAsync(carrito);
                
                var venta = new Venta
                {
                    VentaId = resultado.Id,
                    Folio = resultado.Folio,
                    Fecha_venta = DateTime.Now,
                    Total = carrito.Sum(i => i.producto.Precio * i.cantidad)
                };
                
                ImprimirTicket(venta, carrito);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
        Console.ReadKey();
    }

    static async Task ConsultarVentas(IServiceProvider services)
    {
        Console.Clear();
        Console.WriteLine("--- CONSULTAR VENTAS POR RANGO DE FECHAS ---");

        DateTime startDate, endDate;
        while (true)
        {
            Console.Write("Ingrese Fecha de Inicio (yyyy-mm-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out startDate)) break;
            Console.WriteLine("Formato de fecha inválido. Intente de nuevo.");
        }

        while (true)
        {
            Console.Write("Ingrese Fecha de Fin (yyyy-mm-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out endDate) && endDate.Date >= startDate.Date) break;
            Console.WriteLine("Formato de fecha inválido o la fecha de fin es anterior a la de inicio.");
        }

        try
        {
            using var scope = services.CreateScope();
            var fetchSalesUseCase = scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>();

            var filter = new SaleFilter { StartDate = startDate, EndDate = endDate };
            var sales = fetchSalesUseCase.ExecuteAsync(filter);

            Console.WriteLine("\n--- HISTORIAL DE VENTAS ---");
            Console.WriteLine("{0,-38} {1,-20} {2,15}", "FOLIO", "FECHA", "MONTO TOTAL");
            Console.WriteLine(new string('-', 75));

            bool found = false;
            decimal totalPeriodo = 0;
            await foreach (var venta in sales)
            {
                found = true;
                Console.WriteLine("{0,-38} {1,-20:yyyy-MM-dd HH:mm} {2,15:C2}", venta.Folio, venta.Fecha_venta, venta.Total_ventas);
                totalPeriodo += venta.Total_ventas;
            }

            if (!found)
            {
                Console.WriteLine("No se encontraron ventas en el rango de fechas especificado.");
            }
            else
            {
                Console.WriteLine(new string('-', 75));
                Console.WriteLine("{0,59} {1,15:C2}", "TOTAL DEL PERIODO:", totalPeriodo);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error al consultar las ventas: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
        Console.ReadKey();
    }

    static async Task VerAlertasStock(IServiceProvider services)
    {
        Console.Clear();
        Console.WriteLine("--- ALERTA DE PRODUCTOS CON STOCK BAJO ---");

        int threshold;
        while (true)
        {
            Console.Write("Ingrese el umbral de stock máximo para la alerta (ej. 5): ");
            if (int.TryParse(Console.ReadLine(), out threshold) && threshold > 0) break;
            Console.WriteLine("Valor inválido. Ingrese un número entero positivo.");
        }

        try
        {
            using var scope = services.CreateScope();
            var lowStockUseCase = scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>();

            Console.WriteLine($"\nBuscando productos con stock menor o igual a {threshold}...");
            Console.WriteLine("{0,-5} {1,-30} {2,10}", "ID", "NOMBRE", "STOCK");
            Console.WriteLine(new string('-', 47));

            var productos = lowStockUseCase.ExecuteAsync(threshold);
            bool found = false;
            await foreach (var producto in productos)
            {
                found = true;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("{0,-5} {1,-30} {2,10}", producto.Id, producto.Nombre, producto.Stock);
                Console.ResetColor();
            }

            if (!found)
            {
                Console.WriteLine("¡Buenas noticias! No hay productos con stock crítico.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
        Console.ReadKey();
    }

    static async Task RegistrarCliente(IServiceProvider services)
    {
        Console.Clear();
        Console.WriteLine("--- REGISTRAR NUEVO CLIENTE ---");

        Console.Write("Ingrese el nombre completo del cliente: ");
        string fullName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            Console.ReadKey();
            return;
        }

        string email;
        while (true)
        {
            Console.Write("Ingrese el email del cliente: ");
            email = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("El email no puede estar vacío.");
                continue;
            }
            break;
        }

        try
        {
            using var scope = services.CreateScope();
            var customerRepo = scope.ServiceProvider.GetRequiredService<ICustomerRepository>();

            // Check if email already exists
            var existing = await customerRepo.GetByEmailAsync(email);
            if (existing != null)
            {
                Console.WriteLine("Ya existe un cliente con ese email.");
                Console.ReadKey();
                return;
            }

            var customer = new Customer { FullName = fullName, Email = email };
            var added = await customerRepo.AddAsync(customer);

            Console.WriteLine($"Cliente registrado exitosamente con ID: {added.CustomerId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al registrar cliente: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
        Console.ReadKey();
    }

    static void ImprimirTicket(Venta venta, List<(Producto producto, int cantidad)> items)
    {
        Console.WriteLine("\n" + new string('*', 55));
        Console.WriteLine($"           TICKET DE VENTA");
        Console.WriteLine($"Folio Venta: {venta.Folio}");
        Console.WriteLine($"Fecha: {venta.Fecha_venta:yyyy-MM-dd HH:mm}");
        Console.WriteLine(new string('-', 55));
        Console.WriteLine("{0,-20} {1,10} {2,5} {3,15}", "DESC", "P.UNIT", "CANT", "TOTAL");
        Console.WriteLine(new string('-', 55));

        foreach (var item in items)
        {
            var nombre = item.producto.Nombre.Length > 20 ? item.producto.Nombre.Substring(0, 17) + "..." : item.producto.Nombre;
            Console.WriteLine("{0,-20} {1,10:C2} {2,5} {3,15:C2}", 
                nombre,
                item.producto.Precio,
                item.cantidad, 
                item.producto.Precio * item.cantidad);
        }

        Console.WriteLine(new string('-', 55));
        Console.WriteLine($"TOTAL A PAGAR: {venta.Total:C2}");
        Console.WriteLine(new string('*', 55));
    }
}
