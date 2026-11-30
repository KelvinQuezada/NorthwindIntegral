using System.ComponentModel.DataAnnotations;

namespace NorthwindIntegral.Models;

// Las validaciones se aplican como clases "buddy" mediante MetadataType para no
// modificar las entidades generadas por el scaffold de Database First.

[MetadataType(typeof(CategoryMetadata))]
public partial class Category { }

[MetadataType(typeof(CustomerMetadata))]
public partial class Customer { }

[MetadataType(typeof(EmployeeMetadata))]
public partial class Employee { }

[MetadataType(typeof(EmployeeTerritoryMetadata))]
public partial class EmployeeTerritory { }

[MetadataType(typeof(OrderMetadata))]
public partial class Order { }

[MetadataType(typeof(OrderDetailMetadata))]
public partial class OrderDetail { }

[MetadataType(typeof(ProductMetadata))]
public partial class Product { }

[MetadataType(typeof(RegionMetadata))]
public partial class Region { }

[MetadataType(typeof(ShipperMetadata))]
public partial class Shipper { }

[MetadataType(typeof(SupplierMetadata))]
public partial class Supplier { }

[MetadataType(typeof(TerritoryMetadata))]
public partial class Territory { }

[MetadataType(typeof(UsStateMetadata))]
public partial class UsState { }

public class CategoryMetadata
{
    [Display(Name = "Código")]
    public short CategoryId { get; set; }

    [Display(Name = "Categoría")]
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string CategoryName { get; set; } = null!;

    [Display(Name = "Descripción")]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }
}

public class CustomerMetadata
{
    [Display(Name = "ID cliente")]
    [Required(ErrorMessage = "El ID del cliente es obligatorio.")]
    [StringLength(5, MinimumLength = 5, ErrorMessage = "El ID debe tener 5 caracteres.")]
    public string CustomerId { get; set; } = null!;

    [Display(Name = "Compañía")]
    [Required(ErrorMessage = "La compañía es obligatoria.")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string CompanyName { get; set; } = null!;

    [Display(Name = "Contacto")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? ContactName { get; set; }

    [Display(Name = "Cargo")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? ContactTitle { get; set; }

    [Display(Name = "Dirección")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string? Address { get; set; }

    [Display(Name = "Ciudad")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? City { get; set; }

    [Display(Name = "Región")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Region { get; set; }

    [Display(Name = "Código postal")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string? PostalCode { get; set; }

    [Display(Name = "País")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Country { get; set; }

    [Display(Name = "Teléfono")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? Phone { get; set; }

    [Display(Name = "Fax")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? Fax { get; set; }
}

public class EmployeeMetadata
{
    [Display(Name = "Código")]
    public short EmployeeId { get; set; }

    [Display(Name = "Apellidos")]
    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string LastName { get; set; } = null!;

    [Display(Name = "Nombres")]
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string FirstName { get; set; } = null!;

    [Display(Name = "Cargo")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? Title { get; set; }

    [Display(Name = "Tratamiento")]
    [StringLength(25, ErrorMessage = "Máximo 25 caracteres.")]
    public string? TitleOfCourtesy { get; set; }

    [Display(Name = "Fecha de nacimiento")]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; set; }

    [Display(Name = "Fecha de contratación")]
    [DataType(DataType.Date)]
    public DateOnly? HireDate { get; set; }

    [Display(Name = "Dirección")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string? Address { get; set; }

    [Display(Name = "Ciudad")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? City { get; set; }

    [Display(Name = "Región")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Region { get; set; }

    [Display(Name = "Código postal")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string? PostalCode { get; set; }

    [Display(Name = "País")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Country { get; set; }

    [Display(Name = "Teléfono")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? HomePhone { get; set; }

    [Display(Name = "Extensión")]
    [StringLength(4, ErrorMessage = "Máximo 4 caracteres.")]
    public string? Extension { get; set; }

    [Display(Name = "Notas")]
    [DataType(DataType.MultilineText)]
    public string? Notes { get; set; }

    [Display(Name = "Reporta a")]
    public short? ReportsTo { get; set; }

    [Display(Name = "Ruta de foto")]
    [StringLength(255, ErrorMessage = "Máximo 255 caracteres.")]
    public string? PhotoPath { get; set; }
}

public class EmployeeTerritoryMetadata
{
    [Display(Name = "Empleado")]
    [Required(ErrorMessage = "Seleccione un empleado.")]
    public short EmployeeId { get; set; }

    [Display(Name = "Territorio")]
    [Required(ErrorMessage = "Seleccione un territorio.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string TerritoryId { get; set; } = null!;
}

public class OrderMetadata
{
    [Display(Name = "Pedido")]
    public short OrderId { get; set; }

    [Display(Name = "Cliente")]
    [StringLength(5, ErrorMessage = "Máximo 5 caracteres.")]
    public string? CustomerId { get; set; }

    [Display(Name = "Empleado")]
    public short? EmployeeId { get; set; }

    [Display(Name = "Fecha del pedido")]
    [DataType(DataType.Date)]
    public DateOnly? OrderDate { get; set; }

    [Display(Name = "Fecha requerida")]
    [DataType(DataType.Date)]
    public DateOnly? RequiredDate { get; set; }

    [Display(Name = "Fecha de envío")]
    [DataType(DataType.Date)]
    public DateOnly? ShippedDate { get; set; }

    [Display(Name = "Transportista")]
    public short? ShipVia { get; set; }

    [Display(Name = "Flete")]
    [Range(0, 999999.99, ErrorMessage = "El flete no puede ser negativo.")]
    public decimal? Freight { get; set; }

    [Display(Name = "Enviar a")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string? ShipName { get; set; }

    [Display(Name = "Dirección de envío")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string? ShipAddress { get; set; }

    [Display(Name = "Ciudad de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipCity { get; set; }

    [Display(Name = "Región de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipRegion { get; set; }

    [Display(Name = "Código postal de envío")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string? ShipPostalCode { get; set; }

    [Display(Name = "País de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipCountry { get; set; }
}

public class OrderDetailMetadata
{
    [Display(Name = "Pedido")]
    [Required(ErrorMessage = "Seleccione un pedido.")]
    public short OrderId { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "Seleccione un producto.")]
    public short ProductId { get; set; }

    [Display(Name = "Precio unitario")]
    [Range(0, 999999.99, ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Cantidad")]
    [Range(1, 32767, ErrorMessage = "La cantidad debe estar entre 1 y 32767.")]
    public short Quantity { get; set; }

    [Display(Name = "Descuento")]
    [Range(0, 1, ErrorMessage = "El descuento debe estar entre 0 y 1.")]
    public decimal Discount { get; set; }
}

public class ProductMetadata
{
    [Display(Name = "Código")]
    public short ProductId { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string ProductName { get; set; } = null!;

    [Display(Name = "Proveedor")]
    public short? SupplierId { get; set; }

    [Display(Name = "Categoría")]
    public short? CategoryId { get; set; }

    [Display(Name = "Presentación")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string? QuantityPerUnit { get; set; }

    [Display(Name = "Precio unitario")]
    [Range(0, 999999.99, ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal? UnitPrice { get; set; }

    [Display(Name = "Unidades en stock")]
    [Range(0, 32767, ErrorMessage = "Las unidades no pueden ser negativas.")]
    public short? UnitsInStock { get; set; }

    [Display(Name = "Unidades pedidas")]
    [Range(0, 32767, ErrorMessage = "Las unidades no pueden ser negativas.")]
    public short? UnitsOnOrder { get; set; }

    [Display(Name = "Nivel de reorden")]
    [Range(0, 32767, ErrorMessage = "El nivel no puede ser negativo.")]
    public short? ReorderLevel { get; set; }

    [Display(Name = "Descontinuado")]
    public bool Discontinued { get; set; }
}

public class RegionMetadata
{
    [Display(Name = "Código")]
    public short RegionId { get; set; }

    [Display(Name = "Región")]
    [Required(ErrorMessage = "La descripción de la región es obligatoria.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string RegionDescription { get; set; } = null!;
}

public class ShipperMetadata
{
    [Display(Name = "Código")]
    public short ShipperId { get; set; }

    [Display(Name = "Compañía")]
    [Required(ErrorMessage = "La compañía es obligatoria.")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string CompanyName { get; set; } = null!;

    [Display(Name = "Teléfono")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? Phone { get; set; }
}

public class SupplierMetadata
{
    [Display(Name = "Código")]
    public short SupplierId { get; set; }

    [Display(Name = "Compañía")]
    [Required(ErrorMessage = "La compañía es obligatoria.")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string CompanyName { get; set; } = null!;

    [Display(Name = "Contacto")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? ContactName { get; set; }

    [Display(Name = "Cargo")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? ContactTitle { get; set; }

    [Display(Name = "Dirección")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string? Address { get; set; }

    [Display(Name = "Ciudad")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? City { get; set; }

    [Display(Name = "Región")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Region { get; set; }

    [Display(Name = "Código postal")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string? PostalCode { get; set; }

    [Display(Name = "País")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? Country { get; set; }

    [Display(Name = "Teléfono")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? Phone { get; set; }

    [Display(Name = "Fax")]
    [StringLength(24, ErrorMessage = "Máximo 24 caracteres.")]
    public string? Fax { get; set; }

    [Display(Name = "Sitio web")]
    [Url(ErrorMessage = "Ingrese una URL válida.")]
    public string? Homepage { get; set; }
}

public class TerritoryMetadata
{
    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código del territorio es obligatorio.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string TerritoryId { get; set; } = null!;

    [Display(Name = "Territorio")]
    [Required(ErrorMessage = "La descripción del territorio es obligatoria.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string TerritoryDescription { get; set; } = null!;

    [Display(Name = "Región")]
    [Required(ErrorMessage = "Seleccione una región.")]
    public short RegionId { get; set; }
}

public class UsStateMetadata
{
    [Display(Name = "Código")]
    public short StateId { get; set; }

    [Display(Name = "Estado")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string? StateName { get; set; }

    [Display(Name = "Abreviatura")]
    [StringLength(2, ErrorMessage = "Máximo 2 caracteres.")]
    public string? StateAbbr { get; set; }

    [Display(Name = "Región")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string? StateRegion { get; set; }
}
