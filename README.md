# ??? Sistema Control de Almacén

Sistema de gestión de almacén para empresas de construcción desarrollado con .NET 9 y React.

## ?? Descripción

Sistema completo para la gestión de materiales de construcción, control de inventario, salidas a obras, gestión de proveedores y entradas de mercancía. Ideal para empresas constructoras que necesitan llevar un control detallado de sus materiales y costos por proyecto.

## ? Características Principales

### Backend (.NET 9 + SQL Server)
- ?? **Autenticación JWT** con ASP.NET Core Identity
- ?? **Gestión de Materiales** - CRUD completo con stock mínimo/máximo, alertas y categorización
- ?? **Gestión de Obras** - Control de proyectos con presupuesto y seguimiento
- ?? **Salidas de Materiales** - Registro de entregas a obras con actualización automática de stock
- ?? **Entradas de Materiales** - Registro de compras con actualización de inventario
- ?? **Gestión de Proveedores** - Control de proveedores con información bancaria
- ?? **Dashboard Ejecutivo** - KPIs, alertas de stock, tendencias y análisis
- ?? **Sistema de Notificaciones** - Alertas automáticas de stock bajo/crítico
- ?? **Solicitudes de Materiales** - Workflow de aprobación de solicitudes
- ?? **Transferencias entre Obras** - Movimiento de materiales entre proyectos
- ?? **Devoluciones** - Control de materiales devueltos
- ?? **Reportes** - Generación de reportes en Excel y PDF
- ?? **Auditoría** - Registro completo de operaciones

### Frontend (React + TypeScript)
- ?? Interfaz moderna y responsive
- ?? Diseño profesional con Material-UI
- ?? Adaptado para dispositivos móviles
- ?? Actualización en tiempo real
- ?? Gráficos interactivos
- ?? Autenticación segura con JWT

## ??? Tecnologías Utilizadas

### Backend
- .NET 9 (ASP.NET Core Web API)
- Entity Framework Core 9
- SQL Server
- ASP.NET Core Identity
- AutoMapper
- JWT Bearer Authentication
- Swagger/OpenAPI
- Pattern Repository & Unit of Work
- Clean Architecture

### Frontend
- React 18
- TypeScript
- Axios
- React Router DOM
- Material-UI / Ant Design
- Chart.js / Recharts
- React Hooks

## ?? Estructura del Proyecto

```
SistemaControl/
??? SistemaControl.Domain/          # Entidades y contratos
?   ??? Entities/    # Entidades del dominio
?   ??? Contracts/          # Interfaces
??? SistemaControl.Infrastructure/  # Acceso a datos
? ??? Persistence/       # DbContext y migraciones
?   ??? Repositories/    # Implementación de repositorios
??? SistemaControl.Web/   # API REST
    ??? Controllers/    # Controladores API
    ??? Models/Dto/          # DTOs
    ??? Services/              # Servicios (JWT, etc.)
    ??? Mapping/             # AutoMapper profiles
```

## ?? Instalación y Configuración

### Prerrequisitos
- .NET 9 SDK
- SQL Server 2019 o superior
- Node.js 18+ (para el frontend)
- Visual Studio 2022 o VS Code

### Backend

1. **Clonar el repositorio**
```bash
git clone https://github.com/tu-usuario/sistema-control-almacen.git
cd sistema-control-almacen
```

2. **Configurar cadena de conexión**

Editar `SistemaControl.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tu-servidor;Database=AlmacenDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  },
  "Jwt": {
    "Key": "TuClaveSecretaSuperSeguraDeAlMenos32Caracteres123",
    "Issuer": "SistemaControlAPI",
 "Audience": "SistemaControlClient",
    "ExpiryMinutes": 60
  }
}
```

3. **Restaurar paquetes y ejecutar migraciones**
```bash
cd SistemaControl.Web
dotnet restore
dotnet ef database update --project ../SistemaControl.Infrastructure
```

4. **Ejecutar el backend**
```bash
dotnet run
```

El backend estará disponible en `http://localhost:5000`

### Frontend

1. **Navegar a la carpeta del frontend**
```bash
cd sistemacontrol-frontend
```

2. **Instalar dependencias**
```bash
npm install
```

3. **Configurar la URL de la API**

Editar `src/services/api.ts`:
```typescript
const api = axios.create({
  baseURL: 'http://localhost:5000/api',
  withCredentials: true
});
```

4. **Ejecutar el frontend**
```bash
npm start
```

El frontend estará disponible en `http://localhost:3000`

## ?? Uso

### Registro de Usuario

1. Abrir Swagger UI en `http://localhost:5000`
2. Usar el endpoint `POST /api/accountjwt/register`
3. Registrar un usuario con:
```json
{
  "email": "admin@almacen.com",
  "password": "Admin123",
  "confirmPassword": "Admin123",
  "nombreCompleto": "Administrador Sistema"
}
```

### Login y Autenticación

El sistema usa JWT (JSON Web Tokens) para autenticación:

1. **Login** en `/api/accountjwt/login`
2. Copiar el **token** de la respuesta
3. En Swagger, click en **"Authorize"**
4. Escribir: `Bearer {tu-token}`
5. Ahora puedes acceder a todos los endpoints protegidos

### Datos de Prueba

El sistema incluye datos de prueba:
- **5 Materiales** (Cemento, Ladrillos, Arena, Fierro, Alambre)
- **3 Obras** (Edificio Central, Planta Norte, Oficinas Sur)

## ?? API Endpoints

### Autenticación
- `POST /api/accountjwt/register` - Registrar usuario
- `POST /api/accountjwt/login` - Iniciar sesión
- `GET /api/accountjwt/me` - Obtener usuario actual

### Materiales
- `GET /api/materiales` - Listar materiales
- `POST /api/materiales` - Crear material
- `PUT /api/materiales/{id}` - Actualizar material
- `DELETE /api/materiales/{id}` - Eliminar material

### Obras
- `GET /api/obras` - Listar obras
- `POST /api/obras` - Crear obra
- `PUT /api/obras/{id}` - Actualizar obra
- `DELETE /api/obras/{id}` - Eliminar obra

### Salidas
- `GET /api/salidas` - Listar salidas
- `POST /api/salidas` - Registrar salida
- `GET /api/salidas/{id}` - Ver detalle de salida

### Proveedores
- `GET /api/proveedores` - Listar proveedores
- `POST /api/proveedores` - Crear proveedor
- `PUT /api/proveedores/{id}` - Actualizar proveedor
- `DELETE /api/proveedores/{id}` - Eliminar proveedor

### Entradas
- `GET /api/entradas` - Listar entradas
- `POST /api/entradas` - Registrar entrada
- `GET /api/entradas/{id}` - Ver detalle de entrada

### Dashboard
- `GET /api/dashboard/kpis` - Obtener KPIs
- `GET /api/dashboard/stock-alerts` - Alertas de stock
- `GET /api/dashboard/trends` - Tendencias de consumo

## ?? Seguridad

- ? Contraseñas hasheadas con ASP.NET Core Identity
- ? JWT con expiración configurable
- ? Validación de tokens en cada petición
- ? CORS configurado para orígenes específicos
- ? Políticas de contraseñas robustas
- ? Protección contra inyección SQL (Entity Framework)

## ?? Base de Datos

El sistema usa SQL Server con las siguientes tablas principales:

- `AspNetUsers` - Usuarios del sistema
- `Materiales` - Catálogo de materiales
- `Obras` - Proyectos de construcción
- `Salidas` - Salidas de materiales a obras
- `DetalleSalidas` - Detalles de cada salida
- `Proveedores` - Catálogo de proveedores
- `Entradas` - Entradas de materiales
- `DetalleEntradas` - Detalles de cada entrada
- `SolicitudesMateriales` - Solicitudes de materiales
- `Transferencias` - Transferencias entre obras
- `Devoluciones` - Devoluciones de materiales
- `Notificaciones` - Sistema de notificaciones

## ?? Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ?? Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## ????? Autor

**Tu Nombre**
- GitHub: [@tu-usuario](https://github.com/tu-usuario)
- Email: tu-email@ejemplo.com

## ?? Agradecimientos

- ASP.NET Core Team
- Entity Framework Core Team
- React Team
- Comunidad de desarrolladores

## ?? Soporte

Para soporte y consultas:
- ?? Email: soporte@sistemacontrol.com
- ?? Issues: [GitHub Issues](https://github.com/tu-usuario/sistema-control-almacen/issues)

---

? Si este proyecto te fue útil, dale una estrella en GitHub!
