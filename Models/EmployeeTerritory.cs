using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

/// <summary>
/// Tabla intermedia employee_territories. Su clave primaria es compuesta
/// (employee_id, territory_id); no se añade una clave artificial.
/// </summary>
public partial class EmployeeTerritory
{
    [Display(Name = "Empleado")]
    [Required(ErrorMessage = "Seleccione un empleado.")]
    public short EmployeeId { get; set; }

    [Display(Name = "Territorio")]
    [Required(ErrorMessage = "Seleccione un territorio.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string TerritoryId { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Territory Territory { get; set; } = null!;
}
