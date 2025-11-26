namespace SistemaControl.Domain.Entities;

public class DetalleSalida
{
    public int Id { get; set; }
    public int SalidaId { get; set; }
    public virtual Salida Salida { get; set; } = default!;
    public int MaterialId { get; set; }
    public virtual Material Material { get; set; } = default!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    
    public decimal Subtotal => Cantidad * PrecioUnitario;
}
