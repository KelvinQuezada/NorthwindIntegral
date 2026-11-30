using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class OrderDetailsController : Controller
{
    private readonly NorthwindContext _context;

    public OrderDetailsController(NorthwindContext context) => _context = context;

    // GET: OrderDetails — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.OrderDetails.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.OrderDetails
.Include(e => e.Order)
            .Include(e => e.Product)
            .OrderBy(e => e.OrderId)
            .ThenBy(e => e.ProductId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "OrderDetails";
        ViewBag.Titulo = "Detalles de pedido";
        return View(datos);
    }

    // GET: OrderDetails/Details/5
    public async Task<IActionResult> Details(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();

        var entity = await _context.OrderDetails
.Include(e => e.Order)
            .Include(e => e.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.OrderId == orderId && m.ProductId == productId);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: OrderDetails/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: OrderDetails/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Detalle de pedido creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: OrderDetails/Edit/5
    public async Task<IActionResult> Edit(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();
        var entity = await _context.OrderDetails.FindAsync(new object?[] { orderId, productId });
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: OrderDetails/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short orderId, short productId, [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail entity)
    {
            if (entity.OrderId != orderId) return NotFound();
            if (entity.ProductId != productId) return NotFound();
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
            if (!RegistroExiste(orderId, productId)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: OrderDetails/Delete/5
    public async Task<IActionResult> Delete(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();
        var entity = await _context.OrderDetails
.Include(e => e.Order)
            .Include(e => e.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.OrderId == orderId && m.ProductId == productId);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: OrderDetails/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short orderId, short productId)
    {
        var entity = await _context.OrderDetails.FindAsync(new object?[] { orderId, productId });
        if (entity == null) return NotFound();
        try
        {
            _context.OrderDetails.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar este registro: existen registros relacionados que conservan la integridad referencial.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool RegistroExiste(short orderId, short productId)
    {
        return _context.OrderDetails.Any(e => e.OrderId == orderId && e.ProductId == productId);
    }

    private void CargarListas(OrderDetail? entidad = null)
    {
        ViewData["OrderId"] = new SelectList(_context.Orders.Include(x => x.Customer).AsEnumerable().Select(x => new { x.OrderId, Etiqueta = "#" + x.OrderId + " · " + (x.Customer == null ? "Sin cliente" : x.Customer.CompanyName) }).OrderBy(x => x.OrderId), "OrderId", "Etiqueta", entidad?.OrderId);
        ViewData["ProductId"] = new SelectList(_context.Products.OrderBy(x => x.ProductName).AsEnumerable().Select(x => new { x.ProductId, Etiqueta = x.ProductName }), "ProductId", "Etiqueta", entidad?.ProductId);
    }
}
