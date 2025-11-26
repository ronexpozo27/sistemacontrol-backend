namespace SistemaControl.Web.Models.Dto;

public class ObraDto
{
    public int Id { get; set; }
    public string CodigoObra { get; set; } = default!;
    public string NombreProyecto { get; set; } = default!;
    public string Responsable { get; set; } = default!;
    public string Direccion { get; set; } = default!;
}
