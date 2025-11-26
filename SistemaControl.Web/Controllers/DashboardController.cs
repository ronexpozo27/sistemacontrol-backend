using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaControl.Domain.Contracts;

namespace SistemaControl.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IUnitOfWork uow, ILogger<DashboardController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // GET: api/dashboard/kpis
    [HttpGet("kpis")]
    public async Task<IActionResult> GetKPIs()
    {
        try
        {
            _logger.LogInformation("Obteniendo KPIs del dashboard");

      var materiales = await _uow.Materials.GetAll()
              .Where(m => m.Activo)
   .ToListAsync();

            var fechaInicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        
        var salidas = await _uow.Salidas.GetAll()
    .Where(s => s.Fecha >= fechaInicioMes)
     .ToListAsync();

// Obtener materiales más usados
 var detallesSalidas = await _uow.DetalleSalidas.GetAll()
            .Include(d => d.Material)
                .Include(d => d.Salida)
   .Where(d => d.Salida.Fecha >= DateTime.UtcNow.AddMonths(-1))
          .ToListAsync();

            var materialesMasUsados = detallesSalidas
           .GroupBy(d => new { d.MaterialId, d.Material.Nombre })
  .Select(g => new
  {
         material = g.Key.Nombre,
          cantidadTotal = g.Sum(d => d.Cantidad),
        valorTotal = g.Sum(d => d.Cantidad * d.PrecioUnitario)
                })
       .OrderByDescending(x => x.cantidadTotal)
 .Take(5)
       .ToList();

   var obrasActivas = await _uow.Obras.GetAll()
             .CountAsync(o => o.Activo);

        var kpis = new
    {
    // Inventario
         valorTotalInventario = materiales.Sum(m => m.Stock * m.PrecioUnitario),
          totalMateriales = materiales.Count,
 materialesBajoStock = materiales.Count(m => m.Stock < m.StockMinimo),
          
    // Salidas del mes
     salidasDelMes = salidas.Count,
  valorSalidasMes = salidas.Sum(s => s.Total),
 
                // Materiales más usados
              materialesMasUsados = materialesMasUsados,
    
   // Obras activas
  obrasActivas = obrasActivas
            };

            return Ok(kpis);
 }
  catch (Exception ex)
        {
    _logger.LogError(ex, "Error al obtener KPIs");
   return StatusCode(500, new { message = "Error al obtener KPIs", error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    // GET: api/dashboard/stock-alerts
[HttpGet("stock-alerts")]
    public async Task<IActionResult> GetStockAlerts([FromQuery] int minStock = 50)
    {
        try
        {
      _logger.LogInformation("Obteniendo alertas de stock con minStock={MinStock}", minStock);

          var materialesCriticos = await _uow.Materials.GetAll()
                .Where(m => m.Activo && m.Stock < minStock)
       .OrderBy(m => m.Stock)
        .Select(m => new
      {
     m.Id,
       m.Codigo,
           m.Nombre,
  m.Stock,
   m.PrecioUnitario,
             m.StockMinimo,
 valorInventario = m.Stock * m.PrecioUnitario,
   nivel = m.Stock == 0 ? "Sin Stock" :
   m.Stock < 20 ? "Crítico" : 
               m.Stock < m.StockMinimo ? "Bajo" : "Normal"
  })
          .ToListAsync();

            return Ok(new 
   { 
          alertas = materialesCriticos, 
       total = materialesCriticos.Count 
            });
        }
        catch (Exception ex)
    {
            _logger.LogError(ex, "Error al obtener alertas de stock");
         return StatusCode(500, new { message = "Error al obtener alertas", error = ex.Message });
 }
    }

 // GET: api/dashboard/trends
    [HttpGet("trends")]
    public async Task<IActionResult> GetTrends([FromQuery] int months = 6)
    {
        try
      {
    _logger.LogInformation("Obteniendo tendencias de {Months} meses", months);

            var fechaInicio = DateTime.UtcNow.AddMonths(-months);
  
 var salidas = await _uow.Salidas.GetAll()
         .Where(s => s.Fecha >= fechaInicio)
         .OrderBy(s => s.Fecha)
      .ToListAsync();

          var tendencias = salidas
                .GroupBy(s => new { 
     Año = s.Fecha.Year, 
      Mes = s.Fecha.Month 
            })
             .Select(g => new
       {
           periodo = $"{g.Key.Año}-{g.Key.Mes:D2}",
             año = g.Key.Año,
         mes = g.Key.Mes,
         cantidadSalidas = g.Count(),
               valorTotal = g.Sum(s => s.Total)
          })
    .OrderBy(x => x.año)
    .ThenBy(x => x.mes)
      .ToList();

    return Ok(tendencias);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tendencias");
            return StatusCode(500, new { message = "Error al obtener tendencias", error = ex.Message });
    }
    }

    // GET: api/dashboard/resumen
    [HttpGet("resumen")]
    public async Task<IActionResult> GetResumen()
    {
        try
      {
            var totalMateriales = await _uow.Materials.GetAll()
                .CountAsync(m => m.Activo);

            var totalObras = await _uow.Obras.GetAll()
      .CountAsync(o => o.Activo);

var totalProveedores = await _uow.Proveedores.GetAll()
        .CountAsync(p => p.Activo);

          var salidasHoy = await _uow.Salidas.GetAll()
   .CountAsync(s => s.Fecha.Date == DateTime.UtcNow.Date);

       return Ok(new
            {
      totalMateriales,
  totalObras,
   totalProveedores,
           salidasHoy
        });
        }
        catch (Exception ex)
    {
  _logger.LogError(ex, "Error al obtener resumen");
            return StatusCode(500, new { message = "Error al obtener resumen", error = ex.Message });
        }
    }
}
