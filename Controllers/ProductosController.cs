using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

// ============================================================================
//  ProductosController.cs  -  CRUD de Productos (con relación a Categoría)
// ============================================================================
//  Igual que CategoriasController, pero acá aparece la RELACIÓN:
//    - al listar/ver, usamos Include(p => p.Categoria) para traer el nombre.
//    - al crear/editar, llenamos un desplegable (SelectList) con las categorías.
// ============================================================================
public class ProductosController : Controller
{
    private readonly TiendaDbContext _context;

    public ProductosController(TiendaDbContext context)
    {
        _context = context;
    }

    // GET: /Productos
   /* public async Task<IActionResult> Index()
    {
        // Include trae la Categoria de cada Producto (para mostrar el nombre).
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .ToListAsync();
        return View(productos);
    }*/

    // GET: /Productos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    // GET: /Productos/Create
    public IActionResult Create()
    {
        CargarCategorias(); // Llena el desplegable de categorías.
        return View();
    }

    // POST: /Productos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Precio,Stock,FechaAlta,CategoriaId")] Producto producto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        CargarCategorias(producto.CategoriaId); // Re-cargar si hubo error.
        return View(producto);
    }

    // GET: /Productos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null) return NotFound();
        CargarCategorias(producto.CategoriaId);
        return View(producto);
    }

    // POST: /Productos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Nombre,Precio,Stock,FechaAlta,CategoriaId")] Producto producto)
    {
        if (id != producto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        CargarCategorias(producto.CategoriaId);
        return View(producto);
    }

    // GET: /Productos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    // POST: /Productos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------------------
    //  Método AUXILIAR privado: arma la lista del desplegable de categorías.
    //  SelectList(origen, campoValor, campoTexto, valorSeleccionado).
    //  Lo guardamos en ViewBag para que la vista lo use con asp-items.
    // ------------------------------------------------------------------------
    private void CargarCategorias(int? seleccionada = null)
    {
        ViewBag.Categorias = new SelectList(
            _context.Categorias.OrderBy(c => c.Nombre).ToList(),
            "Id", "Nombre", seleccionada);
    }

    public async Task<IActionResult> Index(string? buscar)
    {
        var query = _context.Productos.Include(p => p.Categoria).AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar))
            query = query.Where(p => p.Nombre.Contains(buscar));
        var lista = await query.OrderByDescending(p => p.Precio).ToListAsync();
        ViewBag.Buscar = buscar;
        return View(lista);
    }


}
