using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class EmployeeTerritoriesController : Controller
{
    private readonly NorthwindContext _context;

    public EmployeeTerritoriesController(NorthwindContext context) => _context = context;

    // GET: EmployeeTerritories — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.EmployeeTerritories.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.EmployeeTerritories
.Include(e => e.Employee)
            .Include(e => e.Territory)
            .OrderBy(e => e.EmployeeId)
            .ThenBy(e => e.TerritoryId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "EmployeeTerritories";
        ViewBag.Titulo = "Empleado–Territorio";
        return View(datos);
    }

    // GET: EmployeeTerritories/Details/5
    public async Task<IActionResult> Details(short? employeeId, string? territoryId)
    {
        if (employeeId == null || territoryId == null) return NotFound();

        var entity = await _context.EmployeeTerritories
.Include(e => e.Employee)
            .Include(e => e.Territory)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: EmployeeTerritories/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: EmployeeTerritories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Asignación empleado-territorio creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: EmployeeTerritories/Edit/5
    public async Task<IActionResult> Edit(short? employeeId, string? territoryId)
    {
        if (employeeId == null || territoryId == null) return NotFound();
        var entity = await _context.EmployeeTerritories.FindAsync(new object?[] { employeeId, territoryId });
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: EmployeeTerritories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short employeeId, string territoryId, [Bind("EmployeeId,TerritoryId")] EmployeeTerritory entity)
    {
            if (entity.EmployeeId != employeeId) return NotFound();
            if (entity.TerritoryId != territoryId) return NotFound();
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
            if (!RegistroExiste(employeeId, territoryId)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: EmployeeTerritories/Delete/5
    public async Task<IActionResult> Delete(short? employeeId, string? territoryId)
    {
        if (employeeId == null || territoryId == null) return NotFound();
        var entity = await _context.EmployeeTerritories
.Include(e => e.Employee)
            .Include(e => e.Territory)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: EmployeeTerritories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short employeeId, string territoryId)
    {
        var entity = await _context.EmployeeTerritories.FindAsync(new object?[] { employeeId, territoryId });
        if (entity == null) return NotFound();
        try
        {
            _context.EmployeeTerritories.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar este registro: existen registros relacionados que conservan la integridad referencial.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool RegistroExiste(short employeeId, string territoryId)
    {
        return _context.EmployeeTerritories.Any(e => e.EmployeeId == employeeId && e.TerritoryId == territoryId);
    }

    private void CargarListas(EmployeeTerritory? entidad = null)
    {
        ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(x => x.LastName).AsEnumerable().Select(x => new { x.EmployeeId, Etiqueta = x.LastName + ", " + x.FirstName }), "EmployeeId", "Etiqueta", entidad?.EmployeeId);
        ViewData["TerritoryId"] = new SelectList(_context.Territories.OrderBy(x => x.TerritoryDescription).AsEnumerable().Select(x => new { x.TerritoryId, Etiqueta = x.TerritoryId + " · " + x.TerritoryDescription }), "TerritoryId", "Etiqueta", entidad?.TerritoryId);
    }
}
