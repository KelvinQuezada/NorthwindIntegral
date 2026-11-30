using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class UsStatesController : Controller
{
    private readonly NorthwindContext _context;

    public UsStatesController(NorthwindContext context) => _context = context;

    // GET: UsStates — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.UsStates.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.UsStates

            .OrderBy(e => e.StateId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "UsStates";
        ViewBag.Titulo = "Estados de EE. UU.";
        return View(datos);
    }

    // GET: UsStates/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.UsStates

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.StateId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: UsStates/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: UsStates/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StateId,StateName,StateAbbr,StateRegion")] UsState entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Estado creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(entity);
    }

    // GET: UsStates/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.UsStates.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: UsStates/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("StateId,StateName,StateAbbr,StateRegion")] UsState entity)
    {
            if (entity.StateId != id) return NotFound();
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

    // GET: UsStates/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.UsStates

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.StateId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: UsStates/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.UsStates.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.UsStates.Remove(entity);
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
        return _context.UsStates.Any(e => e.StateId == id);
    }
}
