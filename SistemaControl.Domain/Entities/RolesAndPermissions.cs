namespace SistemaControl.Domain.Entities;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string GerenteAlmacen = "Gerente de Almacén";
    public const string Almacenero = "Almacenero";
    public const string Supervisor = "Supervisor";
    public const string Consulta = "Solo Consulta";
}

public static class Permissions
{
    // Materiales
    public const string VerMateriales = "materiales.ver";
    public const string CrearMateriales = "materiales.crear";
    public const string EditarMateriales = "materiales.editar";
    public const string EliminarMateriales = "materiales.eliminar";
    
    // Salidas
    public const string VerSalidas = "salidas.ver";
    public const string CrearSalidas = "salidas.crear";
    public const string AnularSalidas = "salidas.anular";
    
    // Entradas
    public const string VerEntradas = "entradas.ver";
    public const string CrearEntradas = "entradas.crear";
 public const string AnularEntradas = "entradas.anular";
 
    // Reportes
    public const string VerReportes = "reportes.ver";
    public const string ExportarReportes = "reportes.exportar";
    
    // Configuración
    public const string ConfigurarSistema = "sistema.configurar";
    public const string GestionarUsuarios = "usuarios.gestionar";
}
