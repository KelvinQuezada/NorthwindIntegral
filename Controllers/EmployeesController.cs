using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class EmployeesController : Controller
{
    private readonly NorthwindContext _context;

    public EmployeesController(NorthwindContext context) => _context = context;

    // GET: Employees — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Employees.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Employees
.Include(e => e.ReportsToNavigation)
            .OrderBy(e => e.EmployeeId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Employees";
        ViewBag.Titulo = "Empleados";
        return View(datos);
    }

    // GET: Employees/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Employees
.Include(e => e.ReportsToNavigation)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EmployeeId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Employees/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Empleado creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: Employees/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Employees.FindAsync(id);
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee entity)
    {
            if (entity.EmployeeId != id) return NotFound();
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

    // GET: Employees/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Employees
.Include(e => e.ReportsToNavigation)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EmployeeId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Employees/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Employees.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Employees.Remove(entity);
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
        return _context.Employees.Any(e => e.EmployeeId == id);
    }

    private void CargarListas(Employee? entidad = null)
    {
        ViewData["ReportsTo"] = new SelectList(_context.Employees.OrderBy(x => x.LastName).AsEnumerable().Select(x => new { x.EmployeeId, Etiqueta = x.LastName + ", " + x.FirstName }), "EmployeeId", "Etiqueta", entidad?.ReportsTo);
    }
}
