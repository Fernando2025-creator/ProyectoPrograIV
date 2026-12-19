using System.Text.Json;
using CafeteriaMVC.Models;
using CafeteriaMVC.ViewModels;

namespace CafeteriaMVC.Services
{
    /// <summary>
    /// Carrito por sesión. No se guarda en la base de datos: el checkout vuelve a
    /// leer precio y stock reales antes de confirmar el pedido.
    /// </summary>
    public sealed class CarritoService
    {
        private const string ClaveSesion = "CafeteriaAurora.Carrito";

        private readonly ISession _session;

        public CarritoService(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext?.Session
                ?? throw new InvalidOperationException("No hay sesión disponible para el carrito.");
        }

        public List<CarritoItemViewModel> Obtener()
        {
            var json = _session.GetString(ClaveSesion);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<CarritoItemViewModel>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<CarritoItemViewModel>>(json)
                       ?? new List<CarritoItemViewModel>();
            }
            catch (JsonException)
            {
                Vaciar();
                return new List<CarritoItemViewModel>();
            }
        }

        public void Guardar(IEnumerable<CarritoItemViewModel> items)
        {
            _session.SetString(ClaveSesion, JsonSerializer.Serialize(items.ToList()));
        }

        public int Contar() => Obtener().Sum(item => item.Cantidad);

        public int Agregar(Producto producto, int cantidad)
        {
            var items = Obtener();
            var item = items.FirstOrDefault(i => i.ProductoId == producto.Id);

            if (item is null)
            {
                item = new CarritoItemViewModel
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    ImagenUrl = producto.ImagenUrl,
                    Precio = producto.Precio,
                    StockDisponible = producto.Stock
                };
                items.Add(item);
            }

            item.Cantidad = Math.Min(item.Cantidad + cantidad, producto.Stock);
            Guardar(items);
            return item.Cantidad;
        }

        public bool Actualizar(int productoId, int cantidad, int stock)
        {
            var items = Obtener();
            var item = items.FirstOrDefault(i => i.ProductoId == productoId);

            if (item is null)
            {
                return false;
            }

            if (cantidad <= 0)
            {
                items.Remove(item);
            }
            else
            {
                item.Cantidad = Math.Min(cantidad, stock);
            }

            Guardar(items);
            return true;
        }

        public void Eliminar(int productoId)
        {
            var items = Obtener();
            items.RemoveAll(item => item.ProductoId == productoId);
            Guardar(items);
        }

        public void Vaciar() => _session.Remove(ClaveSesion);
    }
}
