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
public class MaterialesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

  public MaterialesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET: api/materiales
    [HttpGet]
    public async Task<ActionResult<object>> GetMateriales(
        [FromQuery] string? q = null,
   [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
      try
      {
    var query = _uow.Materials.GetAll().AsNoTracking();

   // Aplicar filtro de búsqueda si existe
       if (!string.IsNullOrWhiteSpace(q))
      {
                query = query.Where(m =>
            m.Codigo.Contains(q) ||
                m.Nombre.Contains(q));
         }

 // Filtrar solo materiales activos
       query = query.Where(m => m.Activo);

            // Obtener el total de registros
   var totalRecords = await query.CountAsync();

            // Ordenar y paginar
         var materiales = await query
              .OrderBy(m => m.Nombre)
       .Skip((page - 1) * pageSize)
     .Take(pageSize)
         .ToListAsync();

      // Mapear a DTO
 var materialesDto = _mapper.Map<List<MaterialDto>>(materiales);

        // Retornar respuesta paginada
  return Ok(new
      {
     data = materialesDto,
      currentPage = page,
      pageSize = pageSize,
        totalRecords = totalRecords,
            totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
      });
        }
  catch (Exception ex)
{
       return StatusCode(500, new { message = "Error al obtener los materiales", error = ex.Message });
        }
    }

    // GET: api/materiales/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialDto>> GetMaterial(int id)
    {
        try
        {
            var material = await _uow.Materials.GetByIdAsync(id);

            if (material == null || !material.Activo)
  {
                return NotFound(new { message = $"Material con ID {id} no encontrado" });
        }

       var materialDto = _mapper.Map<MaterialDto>(material);
  return Ok(materialDto);
        }
        catch (Exception ex)
 {
            return StatusCode(500, new { message = "Error al obtener el material", error = ex.Message });
     }
    }

    // POST: api/materiales
    [HttpPost]
    public async Task<ActionResult<MaterialDto>> CreateMaterial([FromBody] MaterialDto materialDto)
    {
      try
  {
            if (!ModelState.IsValid)
    {
     return BadRequest(ModelState);
            }

            // Verificar si el código ya existe
    var existeCodigo = await _uow.Materials.GetAll()
      .AnyAsync(m => m.Codigo == materialDto.Codigo);

    if (existeCodigo)
            {
return BadRequest(new { message = $"Ya existe un material con el código {materialDto.Codigo}" });
          }

  // Mapear DTO a entidad
     var material = _mapper.Map<Material>(materialDto);
            material.Activo = true;

       // Agregar al repositorio
         await _uow.Materials.AddAsync(material);
            await _uow.CommitAsync();

     // Mapear entidad creada a DTO
       var materialCreado = _mapper.Map<MaterialDto>(material);

      return CreatedAtAction(nameof(GetMaterial), new { id = material.Id }, materialCreado);
    }
    catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al crear el material", error = ex.Message });
        }
    }

    // PUT: api/materiales/5
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateMaterial(int id, [FromBody] MaterialDto materialDto)
    {
        try
        {
            if (!ModelState.IsValid)
       {
         return BadRequest(ModelState);
     }

      if (id != materialDto.Id)
            {
  return BadRequest(new { message = "El ID de la URL no coincide con el ID del material" });
    }

   // Buscar la entidad existente
            var materialExistente = await _uow.Materials.GetByIdAsync(id);

            if (materialExistente == null || !materialExistente.Activo)
            {
   return NotFound(new { message = $"Material con ID {id} no encontrado" });
     }

   // Verificar si el código ya existe en otro material
       var existeCodigo = await _uow.Materials.GetAll()
       .AnyAsync(m => m.Codigo == materialDto.Codigo && m.Id != id);

     if (existeCodigo)
          {
              return BadRequest(new { message = $"Ya existe otro material con el código {materialDto.Codigo}" });
     }

            // Mapear los cambios del DTO a la entidad existente
     _mapper.Map(materialDto, materialExistente);

       // Actualizar
     _uow.Materials.Update(materialExistente);
         await _uow.CommitAsync();

          return NoContent();
        }
        catch (Exception ex)
        {
    return StatusCode(500, new { message = "Error al actualizar el material", error = ex.Message });
        }
    }

  // DELETE: api/materiales/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMaterial(int id)
 {
        try
        {
  // Buscar la entidad
  var material = await _uow.Materials.GetByIdAsync(id);

            if (material == null || !material.Activo)
            {
       return NotFound(new { message = $"Material con ID {id} no encontrado" });
            }

        // Eliminación lógica (soft delete)
       material.Activo = false;
            _uow.Materials.Update(material);
 await _uow.CommitAsync();

       return NoContent();
        }
        catch (Exception ex)
    {
            return StatusCode(500, new { message = "Error al eliminar el material", error = ex.Message });
        }
    }
}
