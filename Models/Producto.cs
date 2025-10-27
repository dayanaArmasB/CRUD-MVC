using System.ComponentModel.DataAnnotations;

namespace TiendaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 100)]
        public int Stock { get; set; }
    }
}
