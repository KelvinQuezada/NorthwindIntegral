using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Shipper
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

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
