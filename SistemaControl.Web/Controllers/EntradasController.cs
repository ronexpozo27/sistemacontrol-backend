using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaControl.Domain.Contracts;
using SistemaControl.Domain.Entities;
using SistemaControl.Web.Models.Dto;

namespace SistemaControl.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EntradasController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public EntradasController(IUnitOfWork uow, IMapper mapper)
    {
  _uow = uow;
        _mapper = mapper;
    }

  // POST: api/entradas
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntradaCreateDto dto)
    {
   try
  {
if (!ModelState.IsValid)
   {
       return BadRequest(ModelState);
     }

    if (dto.Detalles == null || !dto.Detalles.Any())
    {
return BadRequest(new { message = "Debe incluir al menos un detalle en la entrada" });
          }

    // Validar que el proveedor exista
 var proveedor = await _uow.Proveedores.GetByIdAsync(dto.ProveedorId);
      if (proveedor == null || !proveedor.Activo)
{
   return BadRequest(new { message = $"El proveedor con ID {dto.ProveedorId} no existe o no está activo" });
            }

   // Crear entrada
        var entrada = new Entrada
   {
                Fecha = DateTime.UtcNow,
   NumeroDocumento = dto.NumeroDocumento,
    TipoDocumento = Enum.Parse<TipoDocumento>(dto.TipoDocumento),
        ProveedorId = dto.ProveedorId,
       Observaciones = dto.Observaciones,
Estado = EstadoEntrada.Recibido,
  Total = 0,
        Detalles = new List<DetalleEntrada>()
     };

     decimal totalEntrada = 0;

     // Procesar detalles
       foreach (var detalleDto in dto.Detalles)
            {
            if (detalleDto.Cantidad <= 0)
   {
     return BadRequest(new { message = $"La cantidad para el material ID {detalleDto.MaterialId} debe ser mayor a cero" });
     }

         var material = await _uow.Materials.GetByIdAsync(detalleDto.MaterialId);

        if (material == null || !material.Activo)
      {
 return BadRequest(new { message = $"El material con ID {detalleDto.MaterialId} no existe o no está activo" });
 }

     // INCREMENTAR stock (entrada de materiales)
 material.Stock += detalleDto.Cantidad;
 material.PrecioUnitario = detalleDto.PrecioUnitario; // Actualizar precio
                material.FechaUltimaActualizacion = DateTime.UtcNow;
 _uow.Materials.Update(material);

       var detalleEntrada = new DetalleEntrada
      {
      MaterialId = detalleDto.MaterialId,
         Cantidad = detalleDto.Cantidad,
   PrecioUnitario = detalleDto.PrecioUnitario
      };

       entrada.Detalles.Add(detalleEntrada);
  totalEntrada += detalleEntrada.Subtotal;
      }

            entrada.Total = totalEntrada;

            await _uow.Entradas.AddAsync(entrada);
     await _uow.CommitAsync();

   var entradaDto = _mapper.Map<EntradaDto>(entrada);

            return CreatedAtAction(nameof(GetEntrada), new { id = entrada.Id }, new
   {
         message = "Entrada registrada exitosamente",
    data = entradaDto
 });
        }
        catch (Exception ex)
{
return StatusCode(500, new { message = "Error al registrar entrada", error = ex.Message });
        }
 }

    // GET: api/entradas/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<EntradaDto>> GetEntrada(int id)
    {
  try
   {
  var entrada = await _uow.Entradas.GetAll()
      .Include(e => e.Proveedor)
        .Include(e => e.Detalles)
      .ThenInclude(d => d.Material)
    .FirstOrDefaultAsync(e => e.Id == id);

      if (entrada == null)
  {
    return NotFound(new { message = $"Entrada con ID {id} no encontrada" });
            }

   var entradaDto = _mapper.Map<EntradaDto>(entrada);
return Ok(entradaDto);
     }
        catch (Exception ex)
{
return StatusCode(500, new { message = "Error al obtener entrada", error = ex.Message });
    }
    }

    // GET: api/entradas
  [HttpGet]
    public async Task<ActionResult<object>> GetEntradas(
  [FromQuery] int? proveedorId = null,
        [FromQuery] DateTime? fechaInicio = null,
      [FromQuery] DateTime? fechaFin = null,
   [FromQuery] int page = 1,
   [FromQuery] int pageSize = 10)
    {
 try
        {
         var query = _uow.Entradas.GetAll()
          .Include(e => e.Proveedor)
         .Include(e => e.Detalles)
      .ThenInclude(d => d.Material)
          .AsNoTracking();

if (proveedorId.HasValue)
     {
     query = query.Where(e => e.ProveedorId == proveedorId.Value);
   }

       if (fechaInicio.HasValue)
       {
        query = query.Where(e => e.Fecha >= fechaInicio.Value);
   }

            if (fechaFin.HasValue)
     {
       query = query.Where(e => e.Fecha <= fechaFin.Value);
  }

    var totalRecords = await query.CountAsync();

 var entradas = await query
   .OrderByDescending(e => e.Fecha)
       .Skip((page - 1) * pageSize)
       .Take(pageSize)
      .ToListAsync();

      var entradasDto = _mapper.Map<List<EntradaDto>>(entradas);

       return Ok(new
            {
    data = entradasDto,
currentPage = page,
     pageSize = pageSize,
 totalRecords = totalRecords,
totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
   });
        }
    catch (Exception ex)
        {
    return StatusCode(500, new { message = "Error al obtener entradas", error = ex.Message });
        }
}
}
