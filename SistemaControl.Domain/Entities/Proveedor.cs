namespace SistemaControl.Domain.Entities;

public class Proveedor
{
    public int Id { get; set; }
    public string RUC { get; set; } = default!;
    public string RazonSocial { get; set; } = default!;
    public string? NombreComercial { get; set; }
    public string? Contacto { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public string? Banco { get; set; }
    public string? NumeroCuenta { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public virtual ICollection<Entrada> Entradas { get; set; } = new List<Entrada>();
}

public class Entrada
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public string NumeroDocumento { get; set; } = default!;
    public TipoDocumento TipoDocumento { get; set; }
    public int ProveedorId { get; set; }
    public virtual Proveedor Proveedor { get; set; } = default!;
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public EstadoEntrada Estado { get; set; } = EstadoEntrada.Pendiente;
    public string? UsuarioRegistro { get; set; }

    public virtual ICollection<DetalleEntrada> Detalles { get; set; } = new List<DetalleEntrada>();
}

public class DetalleEntrada
{
    public int Id { get; set; }
    public int EntradaId { get; set; }
    public virtual Entrada Entrada { get; set; } = default!;
    public int MaterialId { get; set; }
    public virtual Material Material { get; set; } = default!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    
    public decimal Subtotal => Cantidad * PrecioUnitario;
}

public enum TipoDocumento
{
    Factura,
    Boleta,
    GuiaRemision,
    NotaCredito,
    NotaDebito
}

public enum EstadoEntrada
{
    Pendiente,
    Recibido,
    Parcial,
    Anulado
}
