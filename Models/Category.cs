using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Category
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

    public byte[]? Picture { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
