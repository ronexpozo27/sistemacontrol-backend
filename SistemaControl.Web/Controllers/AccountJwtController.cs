using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SistemaControl.Domain.Entities;
using SistemaControl.Web.Models.Dto;
using SistemaControl.Web.Services;

namespace SistemaControl.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountJwtController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AccountJwtController> _logger;

    public AccountJwtController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
    IJwtTokenService jwtTokenService,
        ILogger<AccountJwtController> logger)
    {
    _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    /// <summary>
    /// POST: api/accountjwt/login
    /// Autentica un usuario y retorna un JWT token
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
 try
      {
       if (!ModelState.IsValid)
   {
    var errors = ModelState.Values
      .SelectMany(v => v.Errors)
         .Select(e => e.ErrorMessage)
     .ToList();
          
          return BadRequest(new { message = "Datos de login inválidos", errors });
  }

      // Buscar usuario por email
       var user = await _userManager.FindByEmailAsync(model.Email);
 
            if (user == null)
         {
    return Unauthorized(new { message = "Credenciales inválidas" });
            }

        // Verificar contraseña
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        
            if (!result.Succeeded)
            {
       if (result.IsLockedOut)
    {
          return BadRequest(new { message = "Usuario bloqueado temporalmente" });
  }
         
        return Unauthorized(new { message = "Credenciales inválidas" });
       }

 // Generar JWT token
            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new
     {
   token = token,
                user = new
   {
          id = user.Id,
           nombre = user.NombreCompleto ?? user.Email,
                    email = user.Email
        }
     });
        }
   catch (Exception ex)
        {
   _logger.LogError(ex, "Error al iniciar sesión");
            return StatusCode(500, new { message = "Error al iniciar sesión", error = ex.Message });
        }
    }

    /// <summary>
    /// POST: api/accountjwt/register
    /// Registra un nuevo usuario y retorna un JWT token
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        try
        {
        _logger.LogInformation("Intento de registro para email: {Email}", model?.Email);

      if (!ModelState.IsValid)
      {
     var errors = ModelState.Values
        .SelectMany(v => v.Errors)
.Select(e => e.ErrorMessage)
              .ToList();
       
          _logger.LogWarning("Validación de modelo fallida: {Errors}", string.Join(", ", errors));
        return BadRequest(new { message = "Datos de registro inválidos", errors });
    }

     // Verificar si el usuario ya existe
   var existingUser = await _userManager.FindByEmailAsync(model.Email);
          if (existingUser != null)
            {
          return BadRequest(new { message = "El email ya está registrado", errors = new[] { "El email ya está en uso" } });
    }

      var user = new ApplicationUser
      {
          UserName = model.Email,
        Email = model.Email,
                NombreCompleto = model.NombreCompleto
   };

     var result = await _userManager.CreateAsync(user, model.Password);

if (result.Succeeded)
     {
          _logger.LogInformation("Usuario creado exitosamente: {Email}", model.Email);
       
       // Generar JWT token
   var token = _jwtTokenService.GenerateToken(user);

        return Ok(new
                {
  token = token,
        user = new
    {
    id = user.Id,
         nombre = user.NombreCompleto,
        email = user.Email
   },
        message = "Usuario registrado exitosamente"
 });
            }

  var identityErrors = result.Errors.Select(e => e.Description).ToList();
   _logger.LogWarning("Error al crear usuario: {Errors}", string.Join(", ", identityErrors));
        
   return BadRequest(new 
            { 
 message = "Error al registrar usuario", 
  errors = identityErrors 
     });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al registrar usuario");
    return StatusCode(500, new { message = "Error al registrar usuario", error = ex.Message });
        }
    }

    /// <summary>
    /// GET: api/accountjwt/me
  /// Obtiene la información del usuario autenticado
    /// </summary>
  [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
 {
       var user = await _userManager.GetUserAsync(User);
      
       if (user == null)
        {
                return Unauthorized(new { message = "Usuario no autenticado" });
            }

    return Ok(new
            {
  user = new
      {
  id = user.Id,
           nombre = user.NombreCompleto,
            email = user.Email,
   userName = user.UserName
            }
   });
     }
        catch (Exception ex)
        {
        _logger.LogError(ex, "Error al obtener usuario actual");
        return StatusCode(500, new { message = "Error al obtener usuario actual", error = ex.Message });
        }
    }
}
