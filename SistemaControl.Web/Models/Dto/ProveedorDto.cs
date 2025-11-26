namespace SistemaControl.Web.Models.Dto;

public class ProveedorDto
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
}

public class EntradaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string NumeroDocumento { get; set; } = default!;
    public string TipoDocumento { get; set; } = default!;
    public int ProveedorId { get; set; }
public string? NombreProveedor { get; set; }
 public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public string Estado { get; set; } = default!;
    public List<DetalleEntradaDto> Detalles { get; set; } = new();
}

public class EntradaCreateDto
{
    public string NumeroDocumento { get; set; } = default!;
    public string TipoDocumento { get; set; } = default!;
    public int ProveedorId { get; set; }
    public string? Observaciones { get; set; }
    public List<DetalleEntradaCreateDto> Detalles { get; set; } = new();
}

public class DetalleEntradaDto
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
  public string? NombreMaterial { get; set; }
public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class DetalleEntradaCreateDto
{
    public int MaterialId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}
