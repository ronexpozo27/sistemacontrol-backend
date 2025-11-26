using SistemaControl.Domain.Entities;

namespace SistemaControl.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AlmacenDbContext ctx)
    {
   // Verificar si las tablas están vacías
        if (!ctx.Materiales.Any() && !ctx.Obras.Any())
        {
     // Seed de Materiales
     var materiales = new List<Material>
          {
         new Material
        {
          Codigo = "MAT001",
    Nombre = "Cemento Portland Tipo I",
         UnidadMedida = "Bolsa",
 PrecioUnitario = 28.50m,
          Stock = 150,
          Activo = true
       },
    new Material
{
        Codigo = "MAT002",
  Nombre = "Ladrillo King Kong 18 huecos",
      UnidadMedida = "Millar",
            PrecioUnitario = 450.00m,
    Stock = 80,
         Activo = true
   },
   new Material
          {
     Codigo = "MAT003",
                Nombre = "Arena Gruesa",
      UnidadMedida = "M3",
    PrecioUnitario = 65.00m,
            Stock = 120,
               Activo = true
       },
       new Material
            {
    Codigo = "MAT004",
         Nombre = "Fierro Corrugado 1/2 pulgada",
         UnidadMedida = "Varilla",
      PrecioUnitario = 32.00m,
      Stock = 200,
        Activo = true
                },
                new Material
              {
      Codigo = "MAT005",
              Nombre = "Alambre Negro N°8",
          UnidadMedida = "Kg",
       PrecioUnitario = 4.50m,
              Stock = 300,
Activo = true
    }
 };

       await ctx.Materiales.AddRangeAsync(materiales);

    // Seed de Obras
  var obras = new List<Obra>
      {
       new Obra
      {
       CodigoObra = "OBR001",
      NombreProyecto = "Proyecto Central - Construccion de Edificio Multifamiliar",
       Responsable = "Ing. Juan Carlos Perez",
        Direccion = "Av. Los Constructores 1234, Lima",
                  Activo = true
                },
new Obra
  {
       CodigoObra = "OBR002",
         NombreProyecto = "Ampliacion de Centro Comercial Plaza Norte",
      Responsable = "Arq. Maria Elena Torres",
          Direccion = "Jr. Comercio 567, Lima",
   Activo = true
          },
     new Obra
     {
    CodigoObra = "OBR003",
          NombreProyecto = "Remodelacion de Hospital Regional",
     Responsable = "Ing. Roberto Sanchez",
             Direccion = "Av. Salud 890, Callao",
      Activo = true
     }
         };

      await ctx.Obras.AddRangeAsync(obras);

  // Guardar todos los cambios
      await ctx.SaveChangesAsync();
        }
    }
}
