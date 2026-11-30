using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class OrdersController : Controller
{
    private readonly NorthwindContext _context;

    public OrdersController(NorthwindContext context) => _context = context;

    // GET: Orders — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Orders.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Orders
.Include(e => e.Customer)
            .Include(e => e.Employee)
            .Include(e => e.ShipViaNavigation)
            .OrderBy(e => e.OrderId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Orders";
        ViewBag.Titulo = "Pedidos";
        return View(datos);
    }

    // GET: Orders/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Orders
.Include(e => e.Customer)
            .Include(e => e.Employee)
            .Include(e => e.ShipViaNavigation)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.OrderId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Orders/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pedido creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: Orders/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Orders.FindAsync(id);
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: Orders/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order entity)
    {
            if (entity.OrderId != id) return NotFound();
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

    // GET: Orders/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Orders
.Include(e => e.Customer)
            .Include(e => e.Employee)
            .Include(e => e.ShipViaNavigation)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.OrderId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Orders/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Orders.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Orders.Remove(entity);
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
        return _context.Orders.Any(e => e.OrderId == id);
    }

    private void CargarListas(Order? entidad = null)
    {
        ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(x => x.CompanyName).AsEnumerable().Select(x => new { x.CustomerId, Etiqueta = x.CompanyName }), "CustomerId", "Etiqueta", entidad?.CustomerId);
        ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(x => x.LastName).AsEnumerable().Select(x => new { x.EmployeeId, Etiqueta = x.LastName + ", " + x.FirstName }), "EmployeeId", "Etiqueta", entidad?.EmployeeId);
        ViewData["ShipVia"] = new SelectList(_context.Shippers.OrderBy(x => x.CompanyName).AsEnumerable().Select(x => new { x.ShipperId, Etiqueta = x.CompanyName }), "ShipperId", "Etiqueta", entidad?.ShipVia);
    }
}
