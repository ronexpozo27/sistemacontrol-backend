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
public class ProveedoresController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ProveedoresController(IUnitOfWork uow, IMapper mapper)
    {
    _uow = uow;
        _mapper = mapper;
    }

  // GET: api/proveedores
    [HttpGet]
    public async Task<ActionResult<object>> GetProveedores(
 [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
 {
            var query = _uow.Proveedores.GetAll().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
  {
          query = query.Where(p =>
       p.RUC.Contains(q) ||
p.RazonSocial.Contains(q) ||
           (p.NombreComercial != null && p.NombreComercial.Contains(q)));
        }

            query = query.Where(p => p.Activo);

  var totalRecords = await query.CountAsync();

    var proveedores = await query
         .OrderBy(p => p.RazonSocial)
  .Skip((page - 1) * pageSize)
 .Take(pageSize)
      .ToListAsync();

            var proveedoresDto = _mapper.Map<List<ProveedorDto>>(proveedores);

            return Ok(new
            {
            data = proveedoresDto,
  currentPage = page,
       pageSize = pageSize,
 totalRecords = totalRecords,
     totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
    });
    }
      catch (Exception ex)
  {
 return StatusCode(500, new { message = "Error al obtener proveedores", error = ex.Message });
   }
    }

    // GET: api/proveedores/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ProveedorDto>> GetProveedor(int id)
    {
    try
{
   var proveedor = await _uow.Proveedores.GetByIdAsync(id);

     if (proveedor == null || !proveedor.Activo)
            {
     return NotFound(new { message = $"Proveedor con ID {id} no encontrado" });
     }

   var proveedorDto = _mapper.Map<ProveedorDto>(proveedor);
            return Ok(proveedorDto);
  }
  catch (Exception ex)
    {
       return StatusCode(500, new { message = "Error al obtener proveedor", error = ex.Message });
        }
    }

    // POST: api/proveedores
    [HttpPost]
    public async Task<ActionResult<ProveedorDto>> CreateProveedor([FromBody] ProveedorDto proveedorDto)
    {
        try
{
if (!ModelState.IsValid)
          {
     return BadRequest(ModelState);
 }

            // Verificar si el RUC ya existe
  var existeRuc = await _uow.Proveedores.GetAll()
    .AnyAsync(p => p.RUC == proveedorDto.RUC);

      if (existeRuc)
  {
         return BadRequest(new { message = $"Ya existe un proveedor con el RUC {proveedorDto.RUC}" });
     }

            var proveedor = _mapper.Map<Proveedor>(proveedorDto);
   proveedor.Activo = true;
   proveedor.FechaRegistro = DateTime.UtcNow;

await _uow.Proveedores.AddAsync(proveedor);
     await _uow.CommitAsync();

      var proveedorCreado = _mapper.Map<ProveedorDto>(proveedor);

            return CreatedAtAction(nameof(GetProveedor), new { id = proveedor.Id }, proveedorCreado);
  }
        catch (Exception ex)
        {
    return StatusCode(500, new { message = "Error al crear proveedor", error = ex.Message });
        }
    }

    // PUT: api/proveedores/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProveedor(int id, [FromBody] ProveedorDto proveedorDto)
    {
        try
        {
            if (!ModelState.IsValid)
   {
      return BadRequest(ModelState);
 }

            if (id != proveedorDto.Id)
{
  return BadRequest(new { message = "El ID no coincide" });
  }

         var proveedorExistente = await _uow.Proveedores.GetByIdAsync(id);

            if (proveedorExistente == null || !proveedorExistente.Activo)
            {
return NotFound(new { message = $"Proveedor con ID {id} no encontrado" });
        }

 // Verificar si el RUC ya existe en otro proveedor
   var existeRuc = await _uow.Proveedores.GetAll()
       .AnyAsync(p => p.RUC == proveedorDto.RUC && p.Id != id);

       if (existeRuc)
   {
       return BadRequest(new { message = $"Ya existe otro proveedor con el RUC {proveedorDto.RUC}" });
            }

      _mapper.Map(proveedorDto, proveedorExistente);

     _uow.Proveedores.Update(proveedorExistente);
            await _uow.CommitAsync();

   return NoContent();
     }
        catch (Exception ex)
{
            return StatusCode(500, new { message = "Error al actualizar proveedor", error = ex.Message });
        }
    }

    // DELETE: api/proveedores/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProveedor(int id)
{
        try
        {
   var proveedor = await _uow.Proveedores.GetByIdAsync(id);

          if (proveedor == null || !proveedor.Activo)
    {
                return NotFound(new { message = $"Proveedor con ID {id} no encontrado" });
          }

  proveedor.Activo = false;
            _uow.Proveedores.Update(proveedor);
      await _uow.CommitAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al eliminar proveedor", error = ex.Message });
    }
    }
}
