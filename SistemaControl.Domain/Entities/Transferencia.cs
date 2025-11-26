namespace SistemaControl.Domain.Entities;

public class Transferencia
{
public int Id { get; set; }
    public string NumeroTransferencia { get; set; } = default!;
    public DateTime FechaTransferencia { get; set; } = DateTime.UtcNow;
    public int ObraOrigenId { get; set; }
    public virtual Obra ObraOrigen { get; set; } = default!;
    public int ObraDestinoId { get; set; }
    public virtual Obra ObraDestino { get; set; } = default!;
    public string AutorizadoPor { get; set; } = default!;
public string? TransportadoPor { get; set; }
    public string? RecibidoPor { get; set; }
  public DateTime? FechaRecepcion { get; set; }
    public EstadoTransferencia Estado { get; set; } = EstadoTransferencia.Pendiente;
    public string? Observaciones { get; set; }
    
    public virtual ICollection<DetalleTransferencia> Detalles { get; set; } = new List<DetalleTransferencia>();
}

public class DetalleTransferencia
{
 public int Id { get; set; }
    public int TransferenciaId { get; set; }
    public virtual Transferencia Transferencia { get; set; } = default!;
    public int MaterialId { get; set; }
    public virtual Material Material { get; set; } = default!;
    public int CantidadEnviada { get; set; }
    public int CantidadRecibida { get; set; }
    public string? Observaciones { get; set; }
}

public enum EstadoTransferencia
{
    Pendiente,
    EnTransito,
    Recibida,
    Cancelada
}
