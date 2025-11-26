namespace SistemaControl.Web.Models.Dto;

public class SalidaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public int ObraId { get; set; }
    public string NombreObra { get; set; } = default!;
    public decimal Total { get; set; }
    public List<DetalleSalidaDto> Detalles { get; set; } = new List<DetalleSalidaDto>();
}
