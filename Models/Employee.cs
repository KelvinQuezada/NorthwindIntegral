using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Employee
{
    [Display(Name = "Código")]
    public short EmployeeId { get; set; }

    [Display(Name = "Apellidos")]
    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string LastName { get; set; } = null!;

    [Display(Name = "Nombres")]
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string FirstName { get; set; } = null!;

    [Display(Name = "Cargo")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? Title { get; set; }

    [Display(Name = "Tratamiento")]
    [StringLength(25, ErrorMessage = "Máximo 25 caracteres.")]
    public string? TitleOfCourtesy { get; set; }

    [Display(Name = "Fecha de nacimiento")]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; set; }

    [Display(Name = "Fecha de contratación")]
    [DataType(DataType.Date)]
    public DateOnly? HireDate { get; set; }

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
    public string? HomePhone { get; set; }

    [Display(Name = "Extensión")]
    [StringLength(4, ErrorMessage = "Máximo 4 caracteres.")]
    public string? Extension { get; set; }

    public byte[]? Photo { get; set; }

    [Display(Name = "Notas")]
    [DataType(DataType.MultilineText)]
    public string? Notes { get; set; }

    [Display(Name = "Reporta a")]
    public short? ReportsTo { get; set; }

    [Display(Name = "Ruta de foto")]
    [StringLength(255, ErrorMessage = "Máximo 255 caracteres.")]
    public string? PhotoPath { get; set; }

    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; } = new List<Employee>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Employee? ReportsToNavigation { get; set; }

    public virtual ICollection<EmployeeTerritory> EmployeeTerritories { get; set; } = new List<EmployeeTerritory>();
}
