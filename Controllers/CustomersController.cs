using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class CustomersController : Controller
{
    private readonly NorthwindContext _context;

    public CustomersController(NorthwindContext context) => _context = context;

    // GET: Customers — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Customers.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Customers

            .OrderBy(e => e.CustomerId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Customers";
        ViewBag.Titulo = "Clientes";
        return View(datos);
    }

    // GET: Customers/Details/5
    public async Task<IActionResult> Details(string? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Customers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CustomerId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Customers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Cliente creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(entity);
    }

    // GET: Customers/Edit/5
    public async Task<IActionResult> Edit(string? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Customers.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer entity)
    {
            if (entity.CustomerId != id) return NotFound();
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

    // GET: Customers/Delete/5
    public async Task<IActionResult> Delete(string? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Customers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CustomerId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Customers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var entity = await _context.Customers.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Customers.Remove(entity);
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
        return _context.Customers.Any(e => e.CustomerId == id);
    }
}
