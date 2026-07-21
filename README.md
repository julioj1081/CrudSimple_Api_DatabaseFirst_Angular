# API CRUD de Fotos con ASP.NET Core y Entity Framework

Este proyecto muestra cómo crear una API REST para realizar operaciones CRUD sobre una tabla de fotografías utilizando **ASP.NET Core**, **Entity Framework Core**, **SQL Server** y **Swagger**.

---

# Requisitos

- .NET 8 (o la versión compatible con tu proyecto)
- SQL Server
- Visual Studio 2022 o superior
- Entity Framework Core Tools

---

# Paso 1. Instalar paquetes NuGet

Instalar los siguientes paquetes desde la consola:

```bash
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Swashbuckle.AspNetCore
```

---

# Paso 2. Configurar Program.cs

Agregar los siguientes servicios:

```csharp
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("*", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

Después de:

```csharp
var app = builder.Build();
```

Agregar:

```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("*");
```

---

# Paso 3. Configurar la conexión a la base de datos

En el archivo **appsettings.json** agregar:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=ALBERTO;Database=FotosCrud;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> **Nota:** Cambia el nombre del servidor (`ALBERTO`) por el correspondiente a tu equipo.

---

# Paso 4. Generar los modelos

Crear las carpetas:

```
Models
Models/ViewModel
```

Después ejecutar el siguiente comando desde la **Package Manager Console**:

```powershell
Scaffold-DbContext "Server=ALBERTO;Database=FotosCrud;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models
```

Este comando generará:

- El contexto (`FotosCrudContext`)
- Las entidades de la base de datos

---

# Paso 5. Registrar el DbContext

En **Program.cs** agregar:

```csharp
var connection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<FotosCrudContext>(options =>
{
    options.UseSqlServer(connection);
});
```

---

# Paso 6. Redireccionar la aplicación a Swagger

Agregar antes de `app.Run();`

```csharp
app.MapGet("/", () => Results.Redirect("/swagger"));
```

Finalmente:

```csharp
app.Run();
```

---

# Paso 7. Configurar LaunchSettings

Si Swagger no abre automáticamente al ejecutar el proyecto, modificar el archivo:

```
Properties/launchSettings.json
```

Cambiar:

```json
"launchBrowser": false
```

por:

```json
"launchBrowser": true
```

---

# Paso 8. Crear la capa de servicios

Crear la carpeta:

```
Services
```

Agregar la clase:

```csharp
public class PhotoServices
{
    private readonly FotosCrudContext _context;

    public PhotoServices(FotosCrudContext fotosCrudContext)
    {
        _context = fotosCrudContext;
    }

    public async Task<bool> InsertFoto(Models.ViewModel.Photos photos)
    {
        var entity = new Photo()
        {
            Nombre = photos.Nombre,
            Descripcion = photos.Descripcion,
            IdPhoto = photos.IdPhoto,
            Url = photos.Url,
        };

        await _context.Photos.AddRangeAsync(entity);

        var result = await _context.SaveChangesAsync();

        return result > 0;
    }
}
```

Registrar el servicio en **Program.cs**:

```csharp
builder.Services.AddScoped<PhotoServices>();
```

---

# Paso 9. Crear el controlador

Crear un controlador llamado:

```
FotoController
```

```csharp
[ApiController]
[Route("api/[controller]")]
public class FotoController : ControllerBase
{
    private readonly PhotoServices _photoService;

    public FotoController(PhotoServices photoServices)
    {
        _photoService = photoServices;
    }

    [HttpPost("CreatePhoto")]
    public async Task<ActionResult<bool>> Create([FromBody] Models.ViewModel.Photos model)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest("Se encontraron campos vacíos");

            return await _photoService.InsertFoto(model);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Error = ex.Message,
                model
            });
        }
    }
}
```

---

# Estructura del proyecto

```
Proyecto
│
├── Controllers
│   └── FotoController.cs
│
├── Models
│   ├── Photo.cs
│   ├── FotosCrudContext.cs
│   └── ViewModel
│       └── Photos.cs
│
├── Services
│   └── PhotoServices.cs
│
├── appsettings.json
├── Program.cs
└── README.md
```

---

# Ejecutar la aplicación

1. Restaurar paquetes.

```bash
dotnet restore
```

2. Compilar el proyecto.

```bash
dotnet build
```

3. Ejecutar la API.

```bash
dotnet run
```

La aplicación abrirá automáticamente Swagger en:

```
https://localhost:xxxx/swagger
```

---

# Tecnologías utilizadas

- ASP.NET Core
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- C#

---

# Próximas operaciones sugeridas

Además del método **CreatePhoto**, se recomienda implementar:

- Obtener todas las fotografías (GET)
- Obtener fotografía por ID (GET)
- Actualizar fotografía (PUT)
- Eliminar fotografía (DELETE)

Con estas operaciones se completa un CRUD básico para la entidad **Photo**.