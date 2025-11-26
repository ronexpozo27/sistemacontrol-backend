using Microsoft.AspNetCore.Identity;

namespace SistemaControl.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    // Propiedades adicionales personalizadas si las necesitas
    public string? NombreCompleto { get; set; }
}
