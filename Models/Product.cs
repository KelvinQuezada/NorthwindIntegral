using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Product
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

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Supplier? Supplier { get; set; }
}
