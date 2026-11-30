using System;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

/// <summary>
/// Tabla intermedia employee_territories. Su clave primaria es compuesta
/// (employee_id, territory_id); no se añade una clave artificial.
/// </summary>
public partial class EmployeeTerritory
{
    public short EmployeeId { get; set; }

    public string TerritoryId { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Territory Territory { get; set; } = null!;
}
