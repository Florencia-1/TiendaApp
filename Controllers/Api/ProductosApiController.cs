using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TiendaApp.Data;
using TiendaApp.Dtos;
using TiendaApp.Models;
using static TiendaApp.Dtos.ProductoDto;

namespace TiendaApp.Controllers.Api;

// ============================================================================
//  ProductosApiController.cs  -  SERIALIZACIÓN y DESERIALIZACIÓN JSON
// ============================================================================
//  SERIALIZAR   = convertir un objeto C#  -->  texto JSON.
//  DESERIALIZAR = convertir texto JSON     -->  objeto C#.
//
//  .NET trae el serializador "System.Text.Json" listo para usar. Cuando una
//  acción de API devuelve un objeto, ASP.NET lo serializa a JSON SOLO.
//  Igual, acá mostramos también el uso MANUAL de JsonSerializer para que el
//  ver el mecanismo "por dentro".
//
//  [ApiController] + [Route("api/[controller]")] hacen que las URLs sean:
//      GET  /api/productosapi
//      GET  /api/productosapi/5
//      POST /api/productosapi
// ============================================================================
[ApiController]
[Route("api/[controller]")]
public class ProductosApiController : ControllerBase
{
    private readonly TiendaDbContext _context;

    public ProductosApiController(TiendaDbContext context)
    {
        _context = context;
    }

    // ------------------------------------------------------------------------
    //  GET /api/productosapi
    //  SERIALIZACIÓN AUTOMÁTICA: devolvemos una lista de DTOs y ASP.NET la
    //  convierte a JSON por nosotros. Usamos DTO para evitar referencias
    //  circulares (Producto -> Categoria -> Productos -> ...).
    // ------------------------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Select(p => new ProductoDto   // "mapeo" Producto -> ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaNombre = p.Categoria!.Nombre
            })
            .ToListAsync();

        return Ok(productos); // 200 OK + JSON
    }

    // ------------------------------------------------------------------------
    //  GET /api/productosapi/exportar
    //  SERIALIZACIÓN MANUAL: mostramos el JSON como TEXTO usando JsonSerializer,
    //  con opciones (indentado y sin escapar tildes/ñ).
    // ------------------------------------------------------------------------
    [HttpGet("exportar")]
    public async Task<IActionResult> Exportar()
    {
        var datos = await _context.Productos
            .Include(p => p.Categoria)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaNombre = p.Categoria!.Nombre
            })
            .ToListAsync();

        var opciones = new JsonSerializerOptions
        {
            WriteIndented = true, // JSON "lindo", con saltos de línea e indentación.
            // Evita que ñ, á, etc. se conviertan en \u00f1:
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // SERIALIZAR: objeto/lista -> string JSON
        string json = JsonSerializer.Serialize(datos, opciones);

        // Lo devolvemos como texto plano para que se vea el JSON crudo.
        return Content(json, "application/json");
    }

    // ------------------------------------------------------------------------
    //  POST /api/productosapi
    //  DESERIALIZACIÓN AUTOMÁTICA: el cuerpo (body) llega como JSON y ASP.NET
    //  lo convierte solo al parámetro "producto" (gracias a [FromBody]).
    //
    //  Probalo con un body como:
    //  { "nombre": "Jugo 1L", "precio": 990, "stock": 30, "categoriaId": 1 }
    // ------------------------------------------------------------------------
    [HttpPost]
    public async Task<ActionResult<Producto>> CrearProducto([FromBody] Producto producto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState); // 400 + errores de validación

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        // 201 Created + la URL del nuevo recurso.
        return CreatedAtAction(nameof(GetProductos), new { id = producto.Id }, producto);
    }

    // ------------------------------------------------------------------------
    //  POST /api/productosapi/importar-texto
    //  DESERIALIZACIÓN MANUAL: recibimos JSON como TEXTO y lo convertimos a
    //  objetos con JsonSerializer.Deserialize. Útil para entender el mecanismo
    //  o para importar un archivo .json subido por el usuario.
    // ------------------------------------------------------------------------
    [HttpPost("importar-texto")]
    public async Task<IActionResult> ImportarTexto([FromBody] JsonElement cuerpo)
    {
        // cuerpo.GetRawText() nos da el JSON original como string.
        string json = cuerpo.GetRawText();

        var opciones = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true // "Nombre" o "nombre" dan igual.
        };

        // DESERIALIZAR: string JSON -> List<Producto>
        var productos = JsonSerializer.Deserialize<List<ProductoImportDTO>>(json, opciones);

        if (productos == null || productos.Count == 0)
            return BadRequest("JSON vacío o inválido.");
        var categorias = (await _context.Categorias.ToListAsync()).ToDictionary(c => c.Nombre.Trim().ToLower(), c => c.Id);
        var nuevos = new List<Producto>();
        int? BuscarCategoriaId(string Nombre)
        {
            var n = Nombre.Trim().ToLower();

            return categorias.TryGetValue(n, out var id) ? id : null;
        }
        foreach(var i in productos)
        {
            var clave = (i.Categoria).Trim().ToLower();
            var categoriaId = BuscarCategoriaId(clave);
            nuevos.Add(new Producto
            {
                Nombre = i.Nombre,
                Precio = i.Precio,
                Stock = i.Stock,
                CategoriaId = categoriaId.Value
            });
        }


        _context.Productos.AddRange(nuevos);
        await _context.SaveChangesAsync();

        return Ok(new { importados = productos.Count });
    }
}
