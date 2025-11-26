namespace SistemaControl.Domain.Entities;

public class Obra
{
    public int Id { get; set; }
    public string CodigoObra { get; set; } = default!;
    public string NombreProyecto { get; set; } = default!;
    public string? Descripcion { get; set; }
    public string? Cliente { get; set; }
    public string Responsable { get; set; } = default!;
    public string? TelefonoResponsable { get; set; }
    public string? EmailResponsable { get; set; }
    public string Direccion { get; set; } = default!;
    public string? Distrito { get; set; }
    public string? Provincia { get; set; }
    public string? Departamento { get; set; }
    public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaFinEstimada { get; set; }
    public DateTime? FechaFinReal { get; set; }
    public decimal PresupuestoTotal { get; set; }
    public decimal PresupuestoMateriales { get; set; }
    public EstadoObra Estado { get; set; } = EstadoObra.EnPlanificacion;
    public bool Activo { get; set; } = true;
    
  // Navegación
    public virtual ICollection<Salida> Salidas { get; set; } = new List<Salida>();
    
    // Propiedades calculadas
    public decimal TotalGastado => Salidas?.Sum(s => s.Total) ?? 0;
    public decimal SaldoPresupuesto => PresupuestoMateriales - TotalGastado;
    public int DiasTranscurridos => (DateTime.UtcNow - FechaInicio).Days;
    public int? DiasRestantes => FechaFinEstimada.HasValue 
        ? (FechaFinEstimada.Value - DateTime.UtcNow).Days 
        : null;
}

public enum EstadoObra
{
    EnPlanificacion,
    EnEjecucion,
    Suspendida,
    Finalizada,
    Cancelada
}
