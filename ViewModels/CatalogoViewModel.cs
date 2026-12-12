using CafeteriaMVC.Models;

namespace CafeteriaMVC.ViewModels
{
    public class CatalogoViewModel
    {
        public List<Producto> Productos { get; set; } = new();
        public List<Categoria> Categorias { get; set; } = new();
        public int? CategoriaId { get; set; }
        public string? Busqueda { get; set; }
        public int TotalProductos { get; set; }
    }
}
