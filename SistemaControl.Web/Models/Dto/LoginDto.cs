using System.ComponentModel.DataAnnotations;

namespace SistemaControl.Web.Models.Dto;

public class LoginDto
{
    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "La contraseña es requerida")]
    public string Password { get; set; } = default!;

    public bool RememberMe { get; set; } = false;
}
