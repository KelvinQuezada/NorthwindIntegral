using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Territory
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

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<EmployeeTerritory> EmployeeTerritories { get; set; } = new List<EmployeeTerritory>();
}
