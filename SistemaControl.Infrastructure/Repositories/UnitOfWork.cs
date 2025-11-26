using SistemaControl.Domain.Contracts;
using SistemaControl.Domain.Entities;
using SistemaControl.Infrastructure.Persistence;

namespace SistemaControl.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AlmacenDbContext _context;
    
    // Repositorios originales
    private IGenericRepository<Material>? _materials;
    private IGenericRepository<Obra>? _obras;
    private IGenericRepository<Salida>? _salidas;
 private IGenericRepository<DetalleSalida>? _detalleSalidas;
    
    // Nuevos repositorios
private IGenericRepository<Proveedor>? _proveedores;
    private IGenericRepository<Entrada>? _entradas;
    private IGenericRepository<DetalleEntrada>? _detalleEntradas;
    private IGenericRepository<SolicitudMaterial>? _solicitudesMateriales;
    private IGenericRepository<DetalleSolicitud>? _detalleSolicitudes;
    private IGenericRepository<Devolucion>? _devoluciones;
private IGenericRepository<DetalleDevolucion>? _detalleDevoluciones;
  private IGenericRepository<Transferencia>? _transferencias;
    private IGenericRepository<DetalleTransferencia>? _detalleTransferencias;
    private IGenericRepository<Notificacion>? _notificaciones;

    public UnitOfWork(AlmacenDbContext context)
    {
  _context = context;
    }

    // Implementación de propiedades originales
    public IGenericRepository<Material> Materials => _materials ??= new GenericRepository<Material>(_context);
    public IGenericRepository<Obra> Obras => _obras ??= new GenericRepository<Obra>(_context);
    public IGenericRepository<Salida> Salidas => _salidas ??= new GenericRepository<Salida>(_context);
    public IGenericRepository<DetalleSalida> DetalleSalidas => _detalleSalidas ??= new GenericRepository<DetalleSalida>(_context);
    
    // Implementación de nuevas propiedades
    public IGenericRepository<Proveedor> Proveedores => _proveedores ??= new GenericRepository<Proveedor>(_context);
    public IGenericRepository<Entrada> Entradas => _entradas ??= new GenericRepository<Entrada>(_context);
    public IGenericRepository<DetalleEntrada> DetalleEntradas => _detalleEntradas ??= new GenericRepository<DetalleEntrada>(_context);
    public IGenericRepository<SolicitudMaterial> SolicitudesMateriales => _solicitudesMateriales ??= new GenericRepository<SolicitudMaterial>(_context);
    public IGenericRepository<DetalleSolicitud> DetalleSolicitudes => _detalleSolicitudes ??= new GenericRepository<DetalleSolicitud>(_context);
    public IGenericRepository<Devolucion> Devoluciones => _devoluciones ??= new GenericRepository<Devolucion>(_context);
    public IGenericRepository<DetalleDevolucion> DetalleDevoluciones => _detalleDevoluciones ??= new GenericRepository<DetalleDevolucion>(_context);
    public IGenericRepository<Transferencia> Transferencias => _transferencias ??= new GenericRepository<Transferencia>(_context);
    public IGenericRepository<DetalleTransferencia> DetalleTransferencias => _detalleTransferencias ??= new GenericRepository<DetalleTransferencia>(_context);
    public IGenericRepository<Notificacion> Notificaciones => _notificaciones ??= new GenericRepository<Notificacion>(_context);

    public async Task<int> CommitAsync()
    {
      return await _context.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
