// ============================================================================
//  Program.cs  -  PUNTO DE ENTRADA de la aplicación
// ============================================================================
//  Cuando ejecutás la app (F5 en Visual Studio o "dotnet run"), .NET empieza
//  AQUÍ. En .NET 8 ya no existe Startup.cs: todo se configura en este archivo.
//
//  El archivo tiene 2 grandes partes:
//    1) CONFIGURACIÓN DE SERVICIOS  -> "qué herramientas va a tener la app"
//       (MVC, conexión a la base de datos, etc.)  --> builder.Services.Add...
//    2) CONFIGURACIÓN DEL PIPELINE  -> "por qué pasos pasa cada pedido HTTP"
//       (manejo de errores, archivos estáticos, ruteo...) --> app.Use...
// ============================================================================

using Microsoft.EntityFrameworkCore; // Para UseSqlServer(...) y demás extensiones de EF Core.
using TiendaApp.Data;                // Para conocer nuestro TiendaDbContext.

// "builder" junta toda la configuración antes de construir la app.
var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// 1) SERVICIOS (Inyección de Dependencias)
// ----------------------------------------------------------------------------

// Habilita el patrón MVC con Controladores + Vistas (Razor .cshtml).
builder.Services.AddControllersWithViews();

// >>> CONEXIÓN A LA BASE DE DATOS <<<
// Registramos nuestro DbContext y le decimos:
//   - que use SQL Server,
//   - con la cadena de conexión llamada "TiendaConnection" (ver appsettings.json).
// A partir de acá, cualquier Controlador puede PEDIR un TiendaDbContext por constructor
// y .NET se lo entrega ya configurado (esto es "inyección de dependencias").
builder.Services.AddDbContext<TiendaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TiendaConnection")));

// Construimos la aplicación con todo lo configurado arriba.
var app = builder.Build();

// ----------------------------------------------------------------------------
// 2) PIPELINE de peticiones HTTP (el orden IMPORTA)
// ----------------------------------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    // En producción: si algo explota, mostramos una página de error amigable...
    app.UseExceptionHandler("/Home/Error");
    // ...y forzamos HTTPS por seguridad (HSTS).
    app.UseHsts();
}

app.UseHttpsRedirection();   // Redirige http:// a https://
app.UseStaticFiles();        // Permite servir CSS, JS e imágenes desde wwwroot/
app.UseRouting();            // Decide qué controlador/acción atiende cada URL
app.UseAuthorization();      // (Reservado para login/permisos; acá no lo usamos aún)

// Ruta por defecto del patrón MVC:  /Controlador/Accion/Id
// Si entrás a "/" sin nada, va a HomeController.Index().
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Arranca el servidor web y se queda escuchando pedidos.
app.Run();
