namespace SistemaControl.Domain.Entities;

public class SolicitudMaterial
{
    public int Id { get; set; }
    public string NumeroSolicitud { get; set; } = default!;
 public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
    public DateTime? FechaRequerida { get; set; }
 public int ObraId { get; set; }
    public virtual Obra Obra { get; set; } = default!;
    public string SolicitadoPor { get; set; } = default!;  // Usuario que solicita
    public string? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
 public Prioridad Prioridad { get; set; } = Prioridad.Normal;
    public string? Observaciones { get; set; }
    public string? MotivoRechazo { get; set; }
    
    public virtual ICollection<DetalleSolicitud> Detalles { get; set; } = new List<DetalleSolicitud>();
}

public class DetalleSolicitud
{
    public int Id { get; set; }
    public int SolicitudId { get; set; }
    public virtual SolicitudMaterial Solicitud { get; set; } = default!;
    public int MaterialId { get; set; }
    public virtual Material Material { get; set; } = default!;
    public int CantidadSolicitada { get; set; }
    public int CantidadAprobada { get; set; }
    public int CantidadEntregada { get; set; }
    public string? Justificacion { get; set; }
}

public enum EstadoSolicitud
{
    Pendiente,
    Aprobada,
    Rechazada,
    EnProceso,
    Completada,
    Cancelada
}

public enum Prioridad
{
    Baja,
    Normal,
    Alta,
Urgente
}
