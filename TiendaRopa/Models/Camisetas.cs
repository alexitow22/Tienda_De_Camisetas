using System.ComponentModel.DataAnnotations;

namespace TiendaRopa.Models
{
    public class Camisetas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 1000, ErrorMessage = "El precio debe ser mayor que 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El color es obligatorio")]
        public string Color { get; set; }

        [Required(ErrorMessage = "La talla es obligatoria")]
        public string Talla { get; set; }

        [Required(ErrorMessage = "La imagen es obligatoria")]
        public string Imagen { get; set; }

    }
}
