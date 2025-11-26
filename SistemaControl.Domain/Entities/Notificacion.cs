namespace SistemaControl.Domain.Entities;

public class Notificacion
{
    public int Id { get; set; }
    public string Titulo { get; set; } = default!;
    public string Mensaje { get; set; } = default!;
    public TipoNotificacion Tipo { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Leida { get; set; } = false;
    public string UsuarioId { get; set; } = default!;
    public virtual ApplicationUser Usuario { get; set; } = default!;
    
    // Datos adicionales para enlazar
    public string? EntidadTipo { get; set; }  // "Material", "Obra", etc.
 public int? EntidadId { get; set; }
}

public enum TipoNotificacion
{
    Info,
Advertencia,
    Critico,
    Exito
}

public static class NotificacionesFactory
{
    public static Notificacion StockBajo(Material material, string usuarioId)
    {
        return new Notificacion
        {
 Titulo = "Stock Bajo",
      Mensaje = $"El material '{material.Nombre}' tiene stock bajo: {material.Stock} unidades",
       Tipo = TipoNotificacion.Advertencia,
       UsuarioId = usuarioId,
        EntidadTipo = "Material",
 EntidadId = material.Id
        };
    }
    
    public static Notificacion StockCritico(Material material, string usuarioId)
    {
        return new Notificacion
        {
            Titulo = "Stock Crítico",
    Mensaje = $"¡URGENTE! El material '{material.Nombre}' está en nivel crítico: {material.Stock} unidades",
            Tipo = TipoNotificacion.Critico,
     UsuarioId = usuarioId,
            EntidadTipo = "Material",
    EntidadId = material.Id
  };
    }
}
