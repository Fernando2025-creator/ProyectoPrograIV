using System.ComponentModel.DataAnnotations;

namespace CafeteriaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 80 caracteres.")]
        [Display(Name = "Nombre del producto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(300, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 300 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(1, 9999, ErrorMessage = "El precio debe estar entre Bs 1 y Bs 9.999.")]
        [Display(Name = "Precio (Bs)")]
        public decimal Precio { get; set; }

        [StringLength(300, ErrorMessage = "La URL de la imagen no puede superar los 300 caracteres.")]
        [Display(Name = "Imagen (URL)")]
        public string ImagenUrl { get; set; } = "/images/productos/placeholder.svg";

        [Display(Name = "Disponible en el menú")]
        public bool Disponible { get; set; } = true;

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, 9999, ErrorMessage = "El stock debe estar entre 0 y 9999 unidades.")]
        [Display(Name = "Stock disponible")]
        public int Stock { get; set; } = 20;

        [Required(ErrorMessage = "Debes seleccionar una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría válida.")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [Display(Name = "Categoría")]
        public Categoria? Categoria { get; set; }
    }
}
