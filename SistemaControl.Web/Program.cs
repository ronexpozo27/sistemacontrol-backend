using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SistemaControl.Domain.Contracts;
using SistemaControl.Domain.Entities;
using SistemaControl.Infrastructure.Persistence;
using SistemaControl.Infrastructure.Repositories;
using SistemaControl.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configurar DbContext con SQL Server
builder.Services.AddDbContext<AlmacenDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar ASP.NET Core Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Configuración de opciones de Identity
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AlmacenDbContext>();

// Configurar JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key not configured"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
    ValidateIssuer = true,
     ValidateAudience = true,
   ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
   ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
    
    // Permitir JWT desde query string para SignalR/WebSockets si es necesario
 options.Events = new JwtBearerEvents
    {
     OnMessageReceived = context =>
        {
      var accessToken = context.Request.Query["access_token"];
if (!string.IsNullOrEmpty(accessToken))
       {
           context.Token = accessToken;
      }
     return Task.CompletedTask;
     }
    };
});

// Registrar JWT Token Service
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// Registrar Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configurar CORS - MEJORADO para permitir credenciales
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://localhost:5173") // URLs comunes de desarrollo
              .AllowAnyMethod()
   .AllowAnyHeader()
      .AllowCredentials(); // Importante para cookies y JWT
    });
});

// Registrar AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Agregar Controllers con configuración JSON mejorada
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configurar para manejar referencias circulares
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
      // Mantener nombres de propiedades como están
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Configurar Swagger/OpenAPI con soporte JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
Title = "Sistema Control de Almacén API",
        Version = "v1",
        Description = "API REST para gestión de almacén de construcción con autenticación JWT",
        Contact = new OpenApiContact
        {
  Name = "Soporte Técnico",
          Email = "soporte@sistemacontrol.com"
        }
    });

    // Configurar Swagger para usar JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
    Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
  {
  {
      new OpenApiSecurityScheme
 {
      Reference = new OpenApiReference
      {
      Type = ReferenceType.SecurityScheme,
    Id = "Bearer"
        }
            },
          Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Ejecutar migraciones y seeding de datos
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
     var context = services.GetRequiredService<AlmacenDbContext>();
  
      logger.LogInformation("Iniciando migración de base de datos...");
        await context.Database.MigrateAsync();
 logger.LogInformation("Migración completada exitosamente");
      
        logger.LogInformation("Iniciando seeding de datos...");
     await DbSeeder.SeedAsync(context);
        logger.LogInformation("Seeding completado exitosamente");
    }
    catch (Exception ex)
 {
       logger.LogError(ex, "Ocurrió un error durante la migración o el seeding de la base de datos");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Habilitar Swagger solo en desarrollo
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
     options.SwaggerEndpoint("/swagger/v1/swagger.json", "Sistema Control API v1");
    options.RoutePrefix = string.Empty; // Swagger en la raíz (http://localhost:5000)
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
    
    // Mostrar errores detallados en desarrollo
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Solo usar HTTPS redirection en producción
if (!app.Environment.IsDevelopment())
{
app.UseHttpsRedirection();
}

// Habilitar CORS ANTES de routing
app.UseCors("AllowAll");

app.UseRouting();

// Habilitar Authentication (debe ir antes de Authorization)
app.UseAuthentication();
app.UseAuthorization();

// Mapear Controllers
app.MapControllers();

// Logging de inicio
var appLogger = app.Services.GetRequiredService<ILogger<Program>>();
appLogger.LogInformation("=================================================");
appLogger.LogInformation("Sistema Control de Almacén API iniciado");
appLogger.LogInformation("Ambiente: {Environment}", app.Environment.EnvironmentName);
appLogger.LogInformation("URL: http://localhost:5000");
appLogger.LogInformation("Swagger UI: http://localhost:5000");
appLogger.LogInformation("=================================================");

app.Run();
