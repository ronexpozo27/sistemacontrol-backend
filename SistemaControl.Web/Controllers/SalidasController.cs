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
public class SalidasController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SalidasController(IUnitOfWork uow, IMapper mapper)
 {
        _uow = uow;
        _mapper = mapper;
    }

    // POST: api/salidas
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SalidaCreateDto dto)
    {
        try
        {
     // Validación: Verificar que el ModelState sea válido
      if (!ModelState.IsValid)
       {
         return BadRequest(ModelState);
            }

            // Validación: Verificar que la lista de detalles no esté vacía
            if (dto.Detalles == null || !dto.Detalles.Any())
            {
           return BadRequest(new { message = "Debe incluir al menos un detalle en la salida" });
 }

            // Validar que la obra exista
            var obra = await _uow.Obras.GetByIdAsync(dto.ObraId);
            if (obra == null || !obra.Activo)
    {
              return BadRequest(new { message = $"La obra con ID {dto.ObraId} no existe o no está activa" });
  }

        // Crear Cabecera: Inicializar nueva entidad Salida
       var salida = new Salida
     {
                Fecha = DateTime.UtcNow,
           ObraId = dto.ObraId,
         Total = 0,
          Detalles = new List<DetalleSalida>()
         };

        decimal totalSalida = 0;

          // Procesamiento de Detalles (Transacción)
  foreach (var detalleDto in dto.Detalles)
            {
      // Validar cantidad
                if (detalleDto.Cantidad <= 0)
       {
    return BadRequest(new { message = $"La cantidad para el material ID {detalleDto.MaterialId} debe ser mayor a cero" });
      }

            // Verificar Stock: Buscar el Material por MaterialId
    var material = await _uow.Materials.GetByIdAsync(detalleDto.MaterialId);

          if (material == null || !material.Activo)
       {
       return BadRequest(new { message = $"El material con ID {detalleDto.MaterialId} no existe o no está activo" });
     }

         // Verificar si hay stock suficiente
            if (material.Stock < detalleDto.Cantidad)
    {
                return BadRequest(new 
          { 
          message = $"Stock insuficiente para el material '{material.Nombre}'. Stock disponible: {material.Stock}, Cantidad solicitada: {detalleDto.Cantidad}" 
         });
       }

    // Descontar Stock: Actualizar la entidad Material
  material.Stock -= detalleDto.Cantidad;
              _uow.Materials.Update(material);

    // Crear Detalle: Agregar DetalleSalida a la colección
     var detalleSalida = new DetalleSalida
                {
      MaterialId = detalleDto.MaterialId,
       Cantidad = detalleDto.Cantidad,
  PrecioUnitario = material.PrecioUnitario // Usar el precio actual del material
                };

       salida.Detalles.Add(detalleSalida);

                // Acumular elsubtotal
       totalSalida += detalleSalida.Subtotal;
            }

            // Cálculo Final: Asignar el total a la salida
            salida.Total = totalSalida;

        // Guardar: Agregar la entidad Salida al repositorio
        await _uow.Salidas.AddAsync(salida);

       // Confirmar todos los cambios (actualizaciones de stock y registro de salida)
 await _uow.CommitAsync();

 // Mapear la entidad creada a DTO para la respuesta
  var salidaDto = _mapper.Map<SalidaDto>(salida);

      return CreatedAtAction(nameof(GetSalida), new { id = salida.Id }, new 
     { 
          message = "Salida registrada exitosamente",
     data = salidaDto
            });
        }
        catch (Exception ex)
        {
    return StatusCode(500, new { message = "Error al registrar la salida", error = ex.Message });
        }
}

    // GET: api/salidas/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SalidaDto>> GetSalida(int id)
    {
        try
        {
        var salida = await _uow.Salidas.GetAll()
       .Include(s => s.Obra)
           .Include(s => s.Detalles)
      .ThenInclude(d => d.Material)
      .FirstOrDefaultAsync(s => s.Id == id);

         if (salida == null)
        {
          return NotFound(new { message = $"Salida con ID {id} no encontrada" });
      }

       var salidaDto = _mapper.Map<SalidaDto>(salida);
  return Ok(salidaDto);
      }
    catch (Exception ex)
  {
            return StatusCode(500, new { message = "Error al obtener la salida", error = ex.Message });
        }
    }

 // GET: api/salidas
  [HttpGet]
    public async Task<ActionResult<object>> GetSalidas(
      [FromQuery] int? obraId = null,
[FromQuery] DateTime? fechaInicio = null,
     [FromQuery] DateTime? fechaFin = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
 var query = _uow.Salidas.GetAll()
       .Include(s => s.Obra)
       .Include(s => s.Detalles)
     .ThenInclude(d => d.Material)
            .AsNoTracking();

// Filtrar por obra si se proporciona
          if (obraId.HasValue)
    {
      query = query.Where(s => s.ObraId == obraId.Value);
       }

    // Filtrar por rango de fechas
            if (fechaInicio.HasValue)
          {
             query = query.Where(s => s.Fecha >= fechaInicio.Value);
       }

        if (fechaFin.HasValue)
      {
     query = query.Where(s => s.Fecha <= fechaFin.Value);
}

     // Obtener el total de registros
            var totalRecords = await query.CountAsync();

            // Ordenar y paginar
            var salidas = await query
   .OrderByDescending(s => s.Fecha)
            .Skip((page - 1) * pageSize)
          .Take(pageSize)
       .ToListAsync();

            // Mapear a DTO
       var salidasDto = _mapper.Map<List<SalidaDto>>(salidas);

            // Retornar respuesta paginada
         return Ok(new
     {
              data = salidasDto,
  currentPage = page,
            pageSize = pageSize,
       totalRecords = totalRecords,
     totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            });
        }
catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener las salidas", error = ex.Message });
        }
    }
}
