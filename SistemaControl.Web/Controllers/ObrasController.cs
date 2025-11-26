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
public class ObrasController : ControllerBase
{
private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ObrasController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET: api/obras
    [HttpGet]
    public async Task<ActionResult<object>> GetObras(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
          var query = _uow.Obras.GetAll().AsNoTracking();

         // Aplicar filtro de búsqueda si existe
        if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(o =>
          o.CodigoObra.Contains(q) ||
         o.NombreProyecto.Contains(q) ||
       o.Responsable.Contains(q));
     }

      // Filtrar solo obras activas
   query = query.Where(o => o.Activo);

   // Obtener el total de registros
            var totalRecords = await query.CountAsync();

            // Ordenar y paginar
        var obras = await query
 .OrderBy(o => o.NombreProyecto)
     .Skip((page - 1) * pageSize)
         .Take(pageSize)
        .ToListAsync();

        // Mapear a DTO
         var obrasDto = _mapper.Map<List<ObraDto>>(obras);

            // Retornar respuesta paginada
  return Ok(new
    {
             data = obrasDto,
        currentPage = page,
            pageSize = pageSize,
           totalRecords = totalRecords,
        totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
    });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener las obras", error = ex.Message });
        }
    }

    // GET: api/obras/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ObraDto>> GetObra(int id)
    {
    try
  {
var obra = await _uow.Obras.GetByIdAsync(id);

       if (obra == null || !obra.Activo)
     {
             return NotFound(new { message = $"Obra con ID {id} no encontrada" });
          }

        var obraDto = _mapper.Map<ObraDto>(obra);
    return Ok(obraDto);
        }
        catch (Exception ex)
{
      return StatusCode(500, new { message = "Error al obtener la obra", error = ex.Message });
        }
    }

    // POST: api/obras
    [HttpPost]
    public async Task<ActionResult<ObraDto>> CreateObra([FromBody] ObraDto obraDto)
    {
        try
   {
            if (!ModelState.IsValid)
            {
     return BadRequest(ModelState);
   }

      // Verificar si el código ya existe
    var existeCodigo = await _uow.Obras.GetAll()
                .AnyAsync(o => o.CodigoObra == obraDto.CodigoObra);

            if (existeCodigo)
    {
     return BadRequest(new { message = $"Ya existe una obra con el código {obraDto.CodigoObra}" });
      }

    // Mapear DTO a entidad
      var obra = _mapper.Map<Obra>(obraDto);
      obra.Activo = true;

    // Agregar al repositorio
await _uow.Obras.AddAsync(obra);
            await _uow.CommitAsync();

 // Mapear entidad creada a DTO
  var obraCreada = _mapper.Map<ObraDto>(obra);

            return CreatedAtAction(nameof(GetObra), new { id = obra.Id }, obraCreada);
        }
      catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al crear la obra", error = ex.Message });
        }
    }

    // PUT: api/obras/5
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateObra(int id, [FromBody] ObraDto obraDto)
    {
     try
        {
  if (!ModelState.IsValid)
          {
      return BadRequest(ModelState);
            }

            if (id != obraDto.Id)
     {
      return BadRequest(new { message = "El ID de la URL no coincide con el ID de la obra" });
   }

    // Buscar la entidad existente
         var obraExistente = await _uow.Obras.GetByIdAsync(id);

          if (obraExistente == null || !obraExistente.Activo)
   {
        return NotFound(new { message = $"Obra con ID {id} no encontrada" });
            }

 // Verificar si el código ya existe en otra obra
   var existeCodigo = await _uow.Obras.GetAll()
   .AnyAsync(o => o.CodigoObra == obraDto.CodigoObra && o.Id != id);

  if (existeCodigo)
  {
    return BadRequest(new { message = $"Ya existe otra obra con el código {obraDto.CodigoObra}" });
    }

            // Mapear los cambios del DTO a la entidad existente
      _mapper.Map(obraDto, obraExistente);

// Actualizar
  _uow.Obras.Update(obraExistente);
            await _uow.CommitAsync();

   return NoContent();
        }
      catch (Exception ex)
        {
     return StatusCode(500, new { message = "Error al actualizar la obra", error = ex.Message });
     }
    }

    // DELETE: api/obras/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteObra(int id)
    {
        try
        {
     // Buscar la entidad
            var obra = await _uow.Obras.GetByIdAsync(id);

    if (obra == null || !obra.Activo)
    {
        return NotFound(new { message = $"Obra con ID {id} no encontrada" });
            }

     // Eliminación lógica (soft delete)
        obra.Activo = false;
      _uow.Obras.Update(obra);
await _uow.CommitAsync();

    return NoContent();
        }
        catch (Exception ex)
     {
            return StatusCode(500, new { message = "Error al eliminar la obra", error = ex.Message });
        }
 }
}
