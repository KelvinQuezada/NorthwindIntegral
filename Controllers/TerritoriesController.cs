using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class TerritoriesController : Controller
{
    private readonly NorthwindContext _context;

    public TerritoriesController(NorthwindContext context) => _context = context;

    // GET: Territories — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Territories.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Territories
.Include(e => e.Region)
            .OrderBy(e => e.TerritoryId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Territories";
        ViewBag.Titulo = "Territorios";
        return View(datos);
    }

    // GET: Territories/Details/5
    public async Task<IActionResult> Details(string? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Territories
.Include(e => e.Region)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.TerritoryId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Territories/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: Territories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TerritoryId,TerritoryDescription,RegionId")] Territory entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Territorio creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: Territories/Edit/5
    public async Task<IActionResult> Edit(string? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Territories.FindAsync(id);
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: Territories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("TerritoryId,TerritoryDescription,RegionId")] Territory entity)
    {
            if (entity.TerritoryId != id) return NotFound();
        if (!ModelState.IsValid)
        {
        CargarListas(entity);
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

    // GET: Territories/Delete/5
    public async Task<IActionResult> Delete(string? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Territories
.Include(e => e.Region)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.TerritoryId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Territories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var entity = await _context.Territories.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Territories.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar este registro: existen registros relacionados que conservan la integridad referencial.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool RegistroExiste(string id)
    {
        return _context.Territories.Any(e => e.TerritoryId == id);
    }

    private void CargarListas(Territory? entidad = null)
    {
        ViewData["RegionId"] = new SelectList(_context.Regions.OrderBy(x => x.RegionDescription), "RegionId", "RegionDescription", entidad?.RegionId);
    }
}
