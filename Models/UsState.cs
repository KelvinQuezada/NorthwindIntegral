using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class UsState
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
