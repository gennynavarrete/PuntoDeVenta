using System.Threading.Tasks;

namespace PuntoVentaApp.Core;

public interface ICustomerRepository
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<Customer> AddAsync(Customer customer);
}