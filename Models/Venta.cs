using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TechNova.Models
{
    public class Venta
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public int ClienteId { get; set; }
        public required Cliente Cliente { get; set; }

        public decimal Total { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new();
    }
}
