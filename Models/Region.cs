using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Region
{
    [Display(Name = "Código")]
    public short RegionId { get; set; }

    [Display(Name = "Región")]
    [Required(ErrorMessage = "La descripción de la región es obligatoria.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string RegionDescription { get; set; } = null!;

    public virtual ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
