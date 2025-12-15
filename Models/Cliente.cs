using System.ComponentModel.DataAnnotations;

namespace TechNova.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public required string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public required string Correo { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public required string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public required string Telefono { get; set; }
    }
}
