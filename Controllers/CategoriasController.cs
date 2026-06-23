using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

// ============================================================================
//  CategoriasController.cs  -  CRUD de Categorías
// ============================================================================
//  CRUD = Create (crear), Read (leer), Update (editar), Delete (borrar).
//  Este controlador es un buen modelo de "cómo el DbContext entra al
//  controlador" y "cómo se consultan y guardan datos con EF Core".
//
//  Para cada operación hay normalmente DOS acciones:
//    - una [HttpGet]  que MUESTRA el formulario,
//    - una [HttpPost] que RECIBE los datos y los guarda.
// ============================================================================
public class CategoriasController : Controller
{
    // El DbContext NO se crea con "new". Llega por INYECCIÓN DE DEPENDENCIAS:
    // como en Program.cs hicimos AddDbContext<TiendaDbContext>(), .NET crea uno
    // por cada pedido y lo pasa por este constructor.
    private readonly TiendaDbContext _context;

    public CategoriasController(TiendaDbContext context)
    {
        _context = context;
    }

    // GET: /Categorias  -> lista todas las categorías
    public async Task<IActionResult> Index()
    {
        // _context.Categorias es la tabla. ToListAsync() ejecuta el SELECT.
        var categorias = await _context.Categorias.ToListAsync();
        return View(categorias);
    }

    // GET: /Categorias/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        // Include() trae también los Productos relacionados (JOIN).
        var categoria = await _context.Categorias
            .Include(c => c.Productos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null) return NotFound();
        return View(categoria);
    }

    // GET: /Categorias/Create  -> muestra el formulario vacío
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Categorias/Create  -> recibe el formulario y guarda
    [HttpPost]
    [ValidateAntiForgeryToken] // Protección contra ataques CSRF.
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] Categoria categoria)
    {
        // ModelState.IsValid verifica las [Anotaciones] del modelo (Required, etc.).
        if (ModelState.IsValid)
        {
            _context.Add(categoria);            // Marca la entidad para insertar.
            await _context.SaveChangesAsync();  // Ejecuta el INSERT real.
            return RedirectToAction(nameof(Index));
        }
        return View(categoria); // Si hay errores, vuelve a mostrar el form.
    }

    // GET: /Categorias/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var categoria = await _context.Categorias.FindAsync(id); // FindAsync busca por PK.
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    // POST: /Categorias/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion")] Categoria categoria)
    {
        if (id != categoria.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(categoria);         // Marca para UPDATE.
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(categoria);
    }

    // GET: /Categorias/Delete/5  -> pide confirmación
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    // POST: /Categorias/Delete/5  -> confirma y borra
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria != null)
        {
            _context.Categorias.Remove(categoria); // Marca para DELETE.
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
