using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Data;

public partial class NorthwindContext
{
    /// <summary>
    /// Las claves sustitutas de la base usan IDENTITY, pero la información no fue
    /// introspeccionada por el scaffold. Se declara explícitamente la generación en
    /// base de datos para que los formularios Create no soliciten esos identificadores.
    /// Las tablas intermedias conservan sus claves compuestas y no se modifican aquí.
    /// </summary>
    private void ConfigureLocalValueGeneration(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().Property(e => e.CategoryId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Employee>().Property(e => e.EmployeeId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Order>().Property(e => e.OrderId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Product>().Property(e => e.ProductId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Region>().Property(e => e.RegionId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Shipper>().Property(e => e.ShipperId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Supplier>().Property(e => e.SupplierId).ValueGeneratedOnAdd();
        modelBuilder.Entity<UsState>().Property(e => e.StateId).ValueGeneratedOnAdd();
    }
}
