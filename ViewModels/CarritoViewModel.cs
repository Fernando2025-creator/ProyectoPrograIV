using CafeteriaMVC.Helpers;

namespace CafeteriaMVC.ViewModels
{
    public class CarritoViewModel
    {
        public List<CarritoItemViewModel> Items { get; set; } = new List<CarritoItemViewModel>();

        public int CantidadTotal => Items.Sum(item => item.Cantidad);

        public decimal Total => Items.Sum(item => item.Subtotal);

        public decimal Subtotal => Items.Sum(item => Moneda.Subtotal(item.Subtotal));

        public decimal Iva => Items.Sum(item => Moneda.Iva(item.Subtotal));
    }
}
