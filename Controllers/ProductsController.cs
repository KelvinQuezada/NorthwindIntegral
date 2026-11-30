using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class ProductsController : Controller
{
    private readonly NorthwindContext _context;

    public ProductsController(NorthwindContext context) => _context = context;

    // GET: Products — paginación LINQ: CountAsync → OrderBy → Skip → Take → ToListAsync
    public async Task<IActionResult> Index(int numeroPagina = 1)
    {
        const int tamanoPagina = 5;
        var totalRegistros = await _context.Products.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);

        var datos = await _context.Products
.Include(e => e.Category)
            .Include(e => e.Supplier)
            .OrderBy(e => e.ProductId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.Controlador = "Products";
        ViewBag.Titulo = "Productos";
        return View(datos);
    }

    // GET: Products/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var entity = await _context.Products
.Include(e => e.Category)
            .Include(e => e.Supplier)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product entity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Producto creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        CargarListas(entity);
        return View(entity);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Products.FindAsync(id);
        if (entity == null) return NotFound();
        CargarListas(entity);
        return View(entity);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product entity)
    {
            if (entity.ProductId != id) return NotFound();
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

    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Products
.Include(e => e.Category)
            .Include(e => e.Supplier)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var entity = await _context.Products.FindAsync(id);
        if (entity == null) return NotFound();
        try
        {
            _context.Products.Remove(entity);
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
        return _context.Products.Any(e => e.ProductId == id);
    }

    private void CargarListas(Product? entidad = null)
    {
        ViewData["CategoryId"] = new SelectList(_context.Categories.OrderBy(x => x.CategoryName), "CategoryId", "CategoryName", entidad?.CategoryId);
        ViewData["SupplierId"] = new SelectList(_context.Suppliers.OrderBy(x => x.CompanyName), "SupplierId", "CompanyName", entidad?.SupplierId);
    }
}
