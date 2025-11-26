namespace SistemaControl.Domain.Entities;

public class Material
{
    public int Id { get; set; }
    public string Codigo { get; set; } = default!;
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public string UnidadMedida { get; set; } = default!;
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; } = 10;
    public int StockMaximo { get; set; } = 1000;
    public string? Ubicacion { get; set; }  // Ej: "Almacén A - Estante 3"
    public string? CodigoBarras { get; set; }
    public string? Categoria { get; set; }  // Ej: "Cemento", "Fierro", "Herramientas"
    public string? Marca { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public DateTime? FechaUltimaActualizacion { get; set; }
    
    // Para cálculo de alertas
public bool RequiereReorden => Stock <= StockMinimo;
    public string NivelStock
    {
        get
        {
      if (Stock == 0) return "Sin Stock";
  if (Stock <= StockMinimo) return "Crítico";
            if (Stock <= (StockMinimo * 1.5)) return "Bajo";
  if (Stock >= StockMaximo) return "Exceso";
            return "Normal";
        }
    }
}
