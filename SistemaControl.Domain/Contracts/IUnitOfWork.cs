using SistemaControl.Domain.Entities;

namespace SistemaControl.Domain.Contracts;

public interface IUnitOfWork : IAsyncDisposable
{
    // Entidades originales
    IGenericRepository<Material> Materials { get; }
    IGenericRepository<Obra> Obras { get; }
    IGenericRepository<Salida> Salidas { get; }
    IGenericRepository<DetalleSalida> DetalleSalidas { get; }
    
    // Nuevas entidades para obra real
    IGenericRepository<Proveedor> Proveedores { get; }
    IGenericRepository<Entrada> Entradas { get; }
    IGenericRepository<DetalleEntrada> DetalleEntradas { get; }
    IGenericRepository<SolicitudMaterial> SolicitudesMateriales { get; }
    IGenericRepository<DetalleSolicitud> DetalleSolicitudes { get; }
    IGenericRepository<Devolucion> Devoluciones { get; }
    IGenericRepository<DetalleDevolucion> DetalleDevoluciones { get; }
    IGenericRepository<Transferencia> Transferencias { get; }
    IGenericRepository<DetalleTransferencia> DetalleTransferencias { get; }
    IGenericRepository<Notificacion> Notificaciones { get; }
    
    Task<int> CommitAsync();
}
