using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Customer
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

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
