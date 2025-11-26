namespace SistemaControl.Domain.Entities;

public class Devolucion
{
    public int Id { get; set; }
    public string NumeroDevolucion { get; set; } = default!;
    public DateTime FechaDevolucion { get; set; } = DateTime.UtcNow;
  public int? SalidaId { get; set; }  // Referencia a la salida original
    public virtual Salida? Salida { get; set; }
  public int ObraId { get; set; }
    public virtual Obra Obra { get; set; } = default!;
    public string DevueltoPor { get; set; } = default!;
  public string? RecibidoPor { get; set; }
    public MotivoDevolucion Motivo { get; set; }
    public string? Observaciones { get; set; }
    public decimal Total { get; set; }
    
    public virtual ICollection<DetalleDevolucion> Detalles { get; set; } = new List<DetalleDevolucion>();
}

public class DetalleDevolucion
{
    public int Id { get; set; }
    public int DevolucionId { get; set; }
    public virtual Devolucion Devolucion { get; set; } = default!;
    public int MaterialId { get; set; }
  public virtual Material Material { get; set; } = default!;
    public int Cantidad { get; set; }
  public decimal PrecioUnitario { get; set; }
    public EstadoMaterial EstadoMaterial { get; set; }
    public string? Observaciones { get; set; }
    
    public decimal Subtotal => Cantidad * PrecioUnitario;
}

public enum MotivoDevolucion
{
    Sobrante,
    Defectuoso,
    Equivocado,
  NoUtilizado,
    CambioDiseno,
    Otro
}

public enum EstadoMaterial
{
    Nuevo,
    Usado,
    Danado,
    Reparable
}
