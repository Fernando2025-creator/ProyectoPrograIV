using System.ComponentModel.DataAnnotations;

namespace CafeteriaMVC.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Ingresa tu nombre.")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa un correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Ingresa un teléfono válido.")]
        [Display(Name = "Teléfono (opcional)")]
        public string? Telefono { get; set; }

        [StringLength(300, ErrorMessage = "Las notas no pueden superar los 300 caracteres.")]
        [Display(Name = "Notas para la cafetería (opcional)")]
        public string? Notas { get; set; }

        [Required(ErrorMessage = "Selecciona un método de pago.")]
        [StringLength(60, ErrorMessage = "El método de pago no es válido.")]
        [Display(Name = "Método de pago (simulado)")]
        public string MetodoPago { get; set; } = "Retiro en tienda";

        public CarritoViewModel Carrito { get; set; } = new CarritoViewModel();
    }
}
