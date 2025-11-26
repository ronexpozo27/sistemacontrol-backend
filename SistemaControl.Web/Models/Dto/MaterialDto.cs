namespace SistemaControl.Web.Models.Dto;

public class MaterialDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = default!;
    public string Nombre { get; set; } = default!;
    public string UnidadMedida { get; set; } = default!;
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
}
