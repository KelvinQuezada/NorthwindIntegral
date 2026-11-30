using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class SuppliersController : Controller
{
    private readonly NorthwindContext _context;

    public SuppliersController(NorthwindContext context) => _context = context;

    // GET: Suppliers — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Suppliers.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Suppliers

            .OrderBy(e => e.SupplierId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Suppliers";
        ViewBag.Titulo = "Proveedores";
        return View(datos);
    }

    // GET: Suppliers/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Suppliers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.SupplierId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Suppliers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Suppliers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proveedor creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(entity);
    }

    // GET: Suppliers/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Suppliers.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Suppliers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier entity)
    {
            if (entity.SupplierId != id) return NotFound();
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

    // GET: Suppliers/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Suppliers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.SupplierId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Suppliers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Suppliers.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Suppliers.Remove(entity);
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
        return _context.Suppliers.Any(e => e.SupplierId == id);
    }
}
