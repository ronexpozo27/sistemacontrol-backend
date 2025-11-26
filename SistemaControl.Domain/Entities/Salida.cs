namespace SistemaControl.Domain.Entities;

public class Salida
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public int ObraId { get; set; }
    public virtual Obra Obra { get; set; } = default!;
 public decimal Total { get; set; }
    public virtual ICollection<DetalleSalida> Detalles { get; set; } = new List<DetalleSalida>();
}
