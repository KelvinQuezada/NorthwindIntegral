using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class OrderDetail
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

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
