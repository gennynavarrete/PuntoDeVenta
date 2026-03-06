using Microsoft.Data.SqlClient;
using PuntoVentaApp.Core;
using System.Threading.Tasks;

namespace PuntoVentaApp.Infraestructura;

/// <summary>
/// Implementación del repositorio de clientes usando ADO.NET y mapeo manual.
/// Utiliza un constructor primario para la inyección de la cadena de conexión.
/// </summary>
public class CustomerRepository(string connectionString) : ICustomerRepository
{
    private readonly string _connectionString = connectionString;

    public async Task<Customer> AddAsync(Customer customer)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string query = @"
            INSERT INTO clientes (FullName, Email, IsActive)
            OUTPUT INSERTED.CustomerId, INSERTED.IsActive
            VALUES (@FullName, @Email, 1);";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            customer.CustomerId = reader.GetInt32(0);
            customer.IsActive = reader.GetBoolean(1);
        }
        return customer;
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string query = "SELECT CustomerId, FullName, Email, IsActive FROM clientes WHERE Email = @Email;";
        
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new Customer
        {
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };
    }
}