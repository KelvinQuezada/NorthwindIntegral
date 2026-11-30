using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NorthwindIntegral.Models;

public partial class Order
{
    [Display(Name = "Pedido")]
    public short OrderId { get; set; }

    [Display(Name = "Cliente")]
    [StringLength(5, ErrorMessage = "Máximo 5 caracteres.")]
    public string? CustomerId { get; set; }

    [Display(Name = "Empleado")]
    public short? EmployeeId { get; set; }

    [Display(Name = "Fecha del pedido")]
    [DataType(DataType.Date)]
    public DateOnly? OrderDate { get; set; }

    [Display(Name = "Fecha requerida")]
    [DataType(DataType.Date)]
    public DateOnly? RequiredDate { get; set; }

    [Display(Name = "Fecha de envío")]
    [DataType(DataType.Date)]
    public DateOnly? ShippedDate { get; set; }

    [Display(Name = "Transportista")]
    public short? ShipVia { get; set; }

    [Display(Name = "Flete")]
    [Range(0, 999999.99, ErrorMessage = "El flete no puede ser negativo.")]
    public decimal? Freight { get; set; }

    [Display(Name = "Enviar a")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string? ShipName { get; set; }

    [Display(Name = "Dirección de envío")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string? ShipAddress { get; set; }

    [Display(Name = "Ciudad de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipCity { get; set; }

    [Display(Name = "Región de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipRegion { get; set; }

    [Display(Name = "Código postal de envío")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    public string? ShipPostalCode { get; set; }

    [Display(Name = "País de envío")]
    [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
    public string? ShipCountry { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Shipper? ShipViaNavigation { get; set; }
}
