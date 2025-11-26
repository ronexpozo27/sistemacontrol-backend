namespace SistemaControl.Web.Models.Dto;

public class DetalleSalidaDto
{
 public int Id { get; set; }
    public int MaterialId { get; set; }
    public string NombreMaterial { get; set; } = default!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
