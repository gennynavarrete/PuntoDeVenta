using Microsoft.Extensions.DependencyInjection;
using PuntoVentaApp.Aplicacion;
using PuntoVentaApp.Core;
using PuntoVentaApp.Infraestructura;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Configuración de Inyección de Dependencias
        var serviceProvider = new ServiceCollection()
            .AddSingleton<string>(_ => "Server=(localdb)\\MSSQLLocalDB;Database=punto_venta_db;Trusted_Connection=True;TrustServerCertificate=True;")
            .AddScoped<IProductoRepositorio, ProductoRepositorio>()
            .AddScoped<IVentaRepositorio, VentaRepositorio>()
            .AddScoped<VentaServicio>()
            .BuildServiceProvider();

        var ventaServicio = serviceProvider.GetService<VentaServicio>();

        // 2. Bucle Principal
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE PUNTO DE VENTA ===");
            
            try
            {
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
                bool agregandoProductos = true;

                while (agregandoProductos)
                {
                    Console.WriteLine("\n--- AGREGAR PRODUCTO ---");
                    Console.Write("Ingrese ID del producto (0 para terminar, -1 para salir del programa): ");
                    
                    var input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input)) continue;
                    
                    if (!int.TryParse(input, out int id)) continue;

                    if (id == -1) return;
                    if (id == 0) break;

                    var producto = await ventaServicio.ObtenerProductoPorIdAsync(id);
                    if (producto == null)
                    {
                        Console.WriteLine("Error: Producto no encontrado.");
                        continue;
                    }

                    if (producto.Stock <= 0)
                    {
                        Console.WriteLine("Error: Producto sin stock.");
                        continue;
                    }

                    Console.Write($"Producto: {producto.Nombre}. Stock: {producto.Stock}. Ingrese Cantidad: ");
                    if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                    {
                        Console.WriteLine("Error: Cantidad inválida.");
                        continue;
                    }

                    if (cantidad > producto.Stock)
                    {
                        Console.WriteLine("Error: Stock insuficiente.");
                        continue;
                    }

                    // Check if already in cart and sum quantity
                    var existingItem = carrito.FirstOrDefault(c => c.producto.Id == producto.Id);
                    if (existingItem.producto != null)
                    {
                         if (existingItem.cantidad + cantidad > producto.Stock)
                         {
                             Console.WriteLine($"Error: Stock insuficiente (Ya tienes {existingItem.cantidad} en carrito).");
                             continue;
                         }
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
                    // 5. Procesar Venta
                    Console.WriteLine("\nProcesando venta...");
                    var resultado = await ventaServicio.ProcesarVentaAsync(carrito);

                    // 6. Mostrar Ticket
                    ImprimirTicket(resultado.Folio, carrito);
                    
                    // Clear cart
                    carrito.Clear();
                }
                
                Console.WriteLine("\nPresione cualquier tecla para realizar otra venta...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOcurrió un error: {ex.Message}");
                Console.WriteLine("Presione cualquier tecla para reiniciar...");
                Console.ReadKey();
            }
        }
    }

    static void ImprimirTicket(string folio, List<(Producto producto, int cantidad)> items)
    {
        decimal total = items.Sum(i => i.producto.Precio * i.cantidad);
        Console.WriteLine("\n" + new string('*', 55));
        Console.WriteLine($"           TICKET DE VENTA");
        Console.WriteLine($"Folio Venta: {folio}");
        Console.WriteLine($"Fecha: {DateTime.Now}");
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
        Console.WriteLine($"TOTAL A PAGAR: {total:C2}");
        Console.WriteLine(new string('*', 55));
    }
}
