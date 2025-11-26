namespace SistemaControl.Web.Models.Dto;

public class SalidaCreateDto
{
    public int ObraId { get; set; }
    public List<DetalleSalidaCreateDto> Detalles { get; set; } = new List<DetalleSalidaCreateDto>();
}
