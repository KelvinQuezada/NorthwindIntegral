using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class ShippersController : Controller
{
    private readonly NorthwindContext _context;

    public ShippersController(NorthwindContext context) => _context = context;

    // GET: Shippers — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Shippers.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Shippers

            .OrderBy(e => e.ShipperId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Shippers";
        ViewBag.Titulo = "Transportistas";
        return View(datos);
    }

    // GET: Shippers/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Shippers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ShipperId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Shippers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Shippers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ShipperId,CompanyName,Phone")] Shipper entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Transportista creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(entity);
    }

    // GET: Shippers/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Shippers.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Shippers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("ShipperId,CompanyName,Phone")] Shipper entity)
    {
            if (entity.ShipperId != id) return NotFound();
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

    // GET: Shippers/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Shippers

            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ShipperId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Shippers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Shippers.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Shippers.Remove(entity);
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
        return _context.Shippers.Any(e => e.ShipperId == id);
    }
}
