using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaControl.Domain.Entities;

namespace SistemaControl.Infrastructure.Persistence;

public class AlmacenDbContext : IdentityDbContext<ApplicationUser>
{
    public AlmacenDbContext(DbContextOptions<AlmacenDbContext> options) : base(options)
    {
    }

    // Entidades principales
    public DbSet<Material> Materiales { get; set; }
    public DbSet<Obra> Obras { get; set; }
    public DbSet<Salida> Salidas { get; set; }
    public DbSet<DetalleSalida> DetalleSalidas { get; set; }
    
    // Nuevas entidades para obra real
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Entrada> Entradas { get; set; }
    public DbSet<DetalleEntrada> DetalleEntradas { get; set; }
  public DbSet<SolicitudMaterial> SolicitudesMateriales { get; set; }
    public DbSet<DetalleSolicitud> DetalleSolicitudes { get; set; }
    public DbSet<Devolucion> Devoluciones { get; set; }
    public DbSet<DetalleDevolucion> DetalleDevoluciones { get; set; }
    public DbSet<Transferencia> Transferencias { get; set; }
    public DbSet<DetalleTransferencia> DetalleTransferencias { get; set; }
    public DbSet<Notificacion> Notificaciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

     // Configuración de Material
      modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id);
     entity.Property(e => e.Codigo).IsRequired().HasMaxLength(30);
       entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.UnidadMedida).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);
 entity.Property(e => e.Activo).IsRequired();
  entity.HasIndex(e => e.Codigo).IsUnique();
            
  // Propiedades calculadas se ignoran
 entity.Ignore(e => e.RequiereReorden);
            entity.Ignore(e => e.NivelStock);
        });

        // Configuración de Obra
        modelBuilder.Entity<Obra>(entity =>
     {
    entity.HasKey(e => e.Id);
entity.Property(e => e.CodigoObra).IsRequired().HasMaxLength(20);
   entity.Property(e => e.NombreProyecto).IsRequired().HasMaxLength(200);
       entity.Property(e => e.Responsable).IsRequired().HasMaxLength(150);
     entity.Property(e => e.Direccion).IsRequired().HasMaxLength(300);
       entity.Property(e => e.PresupuestoTotal).HasPrecision(18, 2);
            entity.Property(e => e.PresupuestoMateriales).HasPrecision(18, 2);
      entity.HasIndex(e => e.CodigoObra).IsUnique();
       
            // Propiedades calculadas se ignoran
 entity.Ignore(e => e.TotalGastado);
     entity.Ignore(e => e.SaldoPresupuesto);
     entity.Ignore(e => e.DiasTranscurridos);
            entity.Ignore(e => e.DiasRestantes);
});

   // Configuración de Salida
        modelBuilder.Entity<Salida>(entity =>
        {
            entity.HasKey(e => e.Id);
 entity.Property(e => e.Fecha).IsRequired();
            entity.Property(e => e.Total).HasPrecision(18, 2);
    entity.HasOne(e => e.Obra)
.WithMany(o => o.Salidas)
      .HasForeignKey(e => e.ObraId)
       .OnDelete(DeleteBehavior.Restrict);
     entity.HasMany(e => e.Detalles)
         .WithOne(d => d.Salida)
      .HasForeignKey(d => d.SalidaId)
       .OnDelete(DeleteBehavior.Cascade);
   });

        // Configuración de DetalleSalida
        modelBuilder.Entity<DetalleSalida>(entity =>
        {
 entity.HasKey(e => e.Id);
     entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);
    entity.Property(e => e.Cantidad).IsRequired();
          entity.HasOne(e => e.Material)
  .WithMany()
    .HasForeignKey(e => e.MaterialId)
     .OnDelete(DeleteBehavior.Restrict);
      entity.Ignore(e => e.Subtotal);
        });

     // Configuración de Proveedor
        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.Id);
     entity.Property(e => e.RUC).IsRequired().HasMaxLength(11);
    entity.Property(e => e.RazonSocial).IsRequired().HasMaxLength(200);
         entity.HasIndex(e => e.RUC).IsUnique();
  });

        // Configuración de Entrada
        modelBuilder.Entity<Entrada>(entity =>
  {
      entity.HasKey(e => e.Id);
   entity.Property(e => e.NumeroDocumento).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Total).HasPrecision(18, 2);
      entity.HasOne(e => e.Proveedor)
          .WithMany(p => p.Entradas)
.HasForeignKey(e => e.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

    // Configuración de DetalleEntrada
        modelBuilder.Entity<DetalleEntrada>(entity =>
        {
       entity.HasKey(e => e.Id);
     entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);
            entity.Ignore(e => e.Subtotal);
   });

        // Configuración de SolicitudMaterial
      modelBuilder.Entity<SolicitudMaterial>(entity =>
        {
            entity.HasKey(e => e.Id);
   entity.Property(e => e.NumeroSolicitud).IsRequired().HasMaxLength(20);
      entity.HasOne(e => e.Obra)
    .WithMany()
          .HasForeignKey(e => e.ObraId)
         .OnDelete(DeleteBehavior.Restrict);
      });

        // Configuración de Devolucion
 modelBuilder.Entity<Devolucion>(entity =>
      {
      entity.HasKey(e => e.Id);
       entity.Property(e => e.NumeroDevolucion).IsRequired().HasMaxLength(20);
          entity.Property(e => e.Total).HasPrecision(18, 2);
   entity.HasOne(e => e.Obra)
 .WithMany()
          .HasForeignKey(e => e.ObraId)
     .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de DetalleDevolucion
        modelBuilder.Entity<DetalleDevolucion>(entity =>
{
            entity.HasKey(e => e.Id);
  entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);
   entity.Ignore(e => e.Subtotal);
        });

        // Configuración de Transferencia
  modelBuilder.Entity<Transferencia>(entity =>
        {
          entity.HasKey(e => e.Id);
            entity.Property(e => e.NumeroTransferencia).IsRequired().HasMaxLength(20);
  entity.HasOne(e => e.ObraOrigen)
      .WithMany()
   .HasForeignKey(e => e.ObraOrigenId)
 .OnDelete(DeleteBehavior.Restrict);
     entity.HasOne(e => e.ObraDestino)
   .WithMany()
      .HasForeignKey(e => e.ObraDestinoId)
      .OnDelete(DeleteBehavior.Restrict);
    });

      // Configuración de Notificacion
        modelBuilder.Entity<Notificacion>(entity =>
     {
     entity.HasKey(e => e.Id);
        entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
      entity.Property(e => e.Mensaje).IsRequired();
 entity.HasOne(e => e.Usuario)
    .WithMany()
       .HasForeignKey(e => e.UsuarioId)
  .OnDelete(DeleteBehavior.Cascade);
     });
    }
}
