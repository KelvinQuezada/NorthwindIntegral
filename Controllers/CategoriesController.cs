using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class CategoriesController : Controller
{
    private readonly NorthwindContext _context;

    public CategoriesController(NorthwindContext context) => _context = context;

    // GET: Categories — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Categories.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Categories

            .OrderBy(e => e.CategoryId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Categories";
        ViewBag.Titulo = "Categorías";
        return View(datos);
    }

    // GET: Categories/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Categories

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CategoryId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Categories/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoryId,CategoryName,Description")] Category entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Categoría creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(entity);
    }

    // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("CategoryId,CategoryName,Description")] Category entity)
    {
            if (entity.CategoryId != id) return NotFound();
        if (!ModelState.IsValid)
        {
            return View(entity);
        }
        try
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Cambios guardados correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RegistroExiste(id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Categories/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Categories

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CategoryId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar este registro: existen registros relacionados que conservan la integridad referencial.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool RegistroExiste(short id)
    {
        return _context.Categories.Any(e => e.CategoryId == id);
    }
}
