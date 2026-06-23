# TiendaApp — Proyecto educativo ASP.NET Core MVC + EF Core

App de ejemplo para enseñar **conexión a base de datos** en C# / Visual Studio:
Code First, DB First y serialización JSON. Dominio: una tienda con
**Productos** y **Categorías** (relación 1‑a‑N).

## Requisitos
- Visual Studio 2022 (carga de trabajo **ASP.NET y desarrollo web**) o `dotnet` SDK 8.
- Acceso a un servidor **SQL Server** con un login (usuario y contraseña).
- Permisos para crear una base (o una base `TiendaDb` ya creada y vacía).

## Cómo ejecutar (Code First, recomendado para empezar)
1. Abrí `TiendaApp.csproj` en Visual Studio.
2. **Configurá la conexión**: en `appsettings.json`, dentro de `ConnectionStrings:TiendaConnection`,
   reemplazá `NOMBRE-O-IP-DEL-SERVIDOR`, `TU_USUARIO` y `TU_PASSWORD` por los datos
   reales de tu servidor SQL Server.
3. Abrí la **Consola del Administrador de paquetes** y ejecutá:
   ```powershell
   Add-Migration InicialDB
   Update-Database
   ```
   Esto crea la base `TiendaDb` con datos de ejemplo en tu servidor.
4. Presioná **F5**. Se abre el navegador en la página de inicio.

> Con la CLI: `dotnet ef migrations add InicialDB` y `dotnet ef database update`,
> luego `dotnet run`.

## Mapa de archivos (qué hace cada uno)
```
TiendaApp/
├── TiendaApp.csproj          → tipo de proyecto y paquetes NuGet
├── Program.cs                → arranque + registro del DbContext (conexión)
├── appsettings.json          → CADENA DE CONEXIÓN y configuración
│
├── Models/                   → entidades = tablas (Code First)
│   ├── Categoria.cs
│   ├── Producto.cs           → tiene la FK CategoriaId
│   └── ErrorViewModel.cs
│
├── Data/
│   └── TiendaDbContext.cs    → PUENTE C# ↔ base (DbSet, seed, relaciones)
│
├── Controllers/              → reciben las URLs y usan el DbContext
│   ├── HomeController.cs
│   ├── CategoriasController.cs
│   ├── ProductosController.cs
│   └── Api/ProductosApiController.cs  → SERIALIZAR/DESERIALIZAR JSON
│
├── Views/                    → páginas Razor (.cshtml)
│   ├── _Layout.cshtml        → plantilla común
│   ├── Home/ Categorias/ Productos/  → CRUD
│
├── Dtos/ProductoDto.cs       → objeto liviano para JSON (evita ciclos)
│
├── DbFirst/                  → enfoque DB FIRST (scaffolding)
│   ├── 00_crear_base_dbfirst.sql
│   ├── README_DbFirst.md     → comando Scaffold-DbContext explicado
│   └── EjemploScaffold/      → muestra del código autogenerado
│
└── EjemplosJson/             → datos .json + guía para probar la API
```

## Los 3 enfoques (resumen)
| Enfoque | Quién manda primero | En este proyecto |
|---------|---------------------|------------------|
| **Code First** | El código C# crea la base | `Models/` + migraciones ✅ |
| **DB First** | La base existe, se generan clases | carpeta `DbFirst/` ✅ |
| **Model First** | Diseño visual `.edmx` → base | sólo TEORÍA (ver manual) |

## Problemas comunes
- *“Login failed for user…”*: revisá User Id/Password y que el login exista en el servidor.
- *No se llega al servidor*: verificá nombre/IP y puerto, y que el SQL Server acepte
  conexiones TCP/IP y autenticación de SQL Server (modo mixto).
- *“No existe la tabla”*: faltó `Update-Database`.
- *Error de certificado en HTTPS/SSL*: ya agregamos `TrustServerCertificate=True`.

> 🔐 **Seguridad:** no subas contraseñas reales a un repositorio. En clase está bien
> dejarlas en `appsettings.json`, pero en proyectos reales usá *User Secrets*
> (`dotnet user-secrets`) o variables de entorno.
