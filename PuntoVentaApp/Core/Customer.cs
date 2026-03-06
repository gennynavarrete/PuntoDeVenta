using System.Text.RegularExpressions;

namespace PuntoVentaApp.Core;

/// <summary>
/// Representa un cliente en el dominio del negocio.
/// </summary>
public partial class Customer
{
    public int CustomerId { get; set; }
    public required string FullName { get; set; }
    public bool IsActive { get; set; }

    /// <summary>
    /// Correo electrónico del cliente.
    /// Se valida el formato en el setter usando la palabra clave 'field'.
    /// </summary>
    public required string Email { get;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !EmailRegex().IsMatch(value))
            {
                throw new ArgumentException("El formato del email no es válido.");
            }
            field = value;
        }
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}