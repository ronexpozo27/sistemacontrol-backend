using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SistemaControl.Domain.Entities;
using SistemaControl.Web.Models.Dto;

namespace SistemaControl.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
  _userManager = userManager;
        _signInManager = signInManager;
 }

    // POST: api/auth/register
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
      try
    {
            if (!ModelState.IsValid)
        {
          return BadRequest(ModelState);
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
         await _signInManager.SignInAsync(user, isPersistent: false);
      return Ok(new
       {
      message = "Usuario registrado exitosamente",
      userId = user.Id,
   email = user.Email,
         nombreCompleto = user.NombreCompleto
           });
   }

            return BadRequest(new { message = "Error al registrar usuario", errors = result.Errors });
        }
        catch (Exception ex)
        {
    return StatusCode(500, new { message = "Error al registrar usuario", error = ex.Message });
        }
    }

    // POST: api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        try
        {
            if (!ModelState.IsValid)
       {
      return BadRequest(ModelState);
 }

            var result = await _signInManager.PasswordSignInAsync(
       model.Email,
         model.Password,
    isPersistent: model.RememberMe,
  lockoutOnFailure: false
       );

       if (result.Succeeded)
          {
     var user = await _userManager.FindByEmailAsync(model.Email);
       return Ok(new
           {
   message = "Inicio de sesión exitoso",
 userId = user?.Id,
          email = user?.Email,
 nombreCompleto = user?.NombreCompleto
   });
            }

       if (result.IsLockedOut)
            {
       return BadRequest(new { message = "Usuario bloqueado" });
            }

      return Unauthorized(new { message = "Email o contraseña incorrectos" });
     }
        catch (Exception ex)
        {
        return StatusCode(500, new { message = "Error al iniciar sesión", error = ex.Message });
        }
    }

    // POST: api/auth/logout
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
   await _signInManager.SignOutAsync();
   return Ok(new { message = "Sesión cerrada exitosamente" });
   }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al cerrar sesión", error = ex.Message });
        }
    }

    // GET: api/auth/me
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
 userId = user.Id,
           email = user.Email,
       nombreCompleto = user.NombreCompleto,
           userName = user.UserName
   });
        }
        catch (Exception ex)
        {
       return StatusCode(500, new { message = "Error al obtener usuario actual", error = ex.Message });
        }
    }
}
