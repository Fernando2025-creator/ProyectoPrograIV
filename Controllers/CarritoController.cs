using System.Security.Claims;
using System.Text.Json;
using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using CafeteriaMVC.Services;
using CafeteriaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CarritoService _carrito;

        public CarritoController(ApplicationDbContext context, CarritoService carrito)
        {
            _context = context;
            _carrito = carrito;
        }

        public async Task<IActionResult> Index()
        {
            return View(new CarritoViewModel { Items = await ObtenerItemsActualizadosAsync() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int id, int cantidad = 1)
        {
            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null || !producto.Disponible || producto.Stock <= 0)
            {
                return Respuesta(false, "Este producto no está disponible en este momento.");
            }

            cantidad = Math.Clamp(cantidad, 1, 20);
            var enCarrito = _carrito.Obtener().FirstOrDefault(item => item.ProductoId == id);
            var objetivo = (enCarrito?.Cantidad ?? 0) + cantidad;

            if (objetivo > producto.Stock)
            {
                return Respuesta(false, $"Solo quedan {producto.Stock} unidades de {producto.Nombre}.");
            }

            _carrito.Agregar(producto, cantidad);
            return Respuesta(true, $"{producto.Nombre} se agregó al carrito.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(int id, int cantidad)
        {
            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return Respuesta(false, "El producto ya no está en la carta.");
            }

            cantidad = Math.Clamp(cantidad, 0, producto.Stock);
            if (!_carrito.Actualizar(id, cantidad, producto.Stock))
            {
                return Respuesta(false, "No se encontró el producto en el carrito.");
            }

            return Respuesta(true, cantidad == 0 ? "Producto eliminado del carrito." : "Cantidad actualizada.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            _carrito.Eliminar(id);
            return Respuesta(true, "Producto eliminado del carrito.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vaciar()
        {
            _carrito.Vaciar();
            return Respuesta(true, "Carrito vaciado.");
        }

        public async Task<IActionResult> Checkout()
        {
            var items = await ObtenerItemsActualizadosAsync();
            if (items.Count == 0)
            {
                TempData["Error"] = "Tu carrito está vacío. Agrega una bebida antes de continuar.";
                return RedirectToAction(nameof(Index));
            }

            return View(new CheckoutViewModel { Carrito = new CarritoViewModel { Items = items } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel modelo)
        {
            var items = await ObtenerItemsActualizadosAsync();
            modelo.Carrito = new CarritoViewModel { Items = items };

            if (items.Count == 0)
            {
                TempData["Error"] = "Tu carrito está vacío. Agrega una bebida antes de continuar.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            await using var transaccion = await _context.Database.BeginTransactionAsync();

            var pedido = new Pedido
            {
                Codigo = GenerarCodigo(),
                Fecha = DateTime.Now,
                ClienteNombre = modelo.Nombre.Trim(),
                ClienteEmail = modelo.Email.Trim(),
                ClienteTelefono = modelo.Telefono?.Trim(),
                Notas = modelo.Notas?.Trim(),
                MetodoPago = modelo.MetodoPago,
                Total = modelo.Carrito.Total,
                UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            foreach (var item in items)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Id == item.ProductoId);

                if (producto is null || !producto.Disponible)
                {
                    ModelState.AddModelError(string.Empty, $"{item.Nombre} ya no está disponible. Revisa tu carrito.");
                    return View(modelo);
                }

                // Actualización condicional: si otro pedido consumió el stock, no se descuenta.
                var afectados = await _context.Productos
                    .Where(p => p.Id == item.ProductoId && p.Stock >= item.Cantidad)
                    .ExecuteUpdateAsync(cambios =>
                        cambios.SetProperty(p => p.Stock, p => p.Stock - item.Cantidad));

                if (afectados == 0)
                {
                    ModelState.AddModelError(string.Empty,
                        $"No hay stock suficiente de {item.Nombre}. Ajusta la cantidad e inténtalo de nuevo.");
                    return View(modelo);
                }

                pedido.Detalles.Add(new PedidoDetalle
                {
                    ProductoId = item.ProductoId,
                    NombreProducto = producto.Nombre,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio
                });
            }

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            _carrito.Vaciar();
            return RedirectToAction(nameof(Confirmacion), new { id = pedido.Id });
        }

        public async Task<IActionResult> Confirmacion(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Detalles)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido is null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        private async Task<List<CarritoItemViewModel>> ObtenerItemsActualizadosAsync()
        {
            var items = _carrito.Obtener();
            if (items.Count == 0)
            {
                return items;
            }

            var ids = items.Select(item => item.ProductoId).ToList();
            var productos = await _context.Productos
                .AsNoTracking()
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            var actualizados = new List<CarritoItemViewModel>();
            foreach (var item in items)
            {
                var producto = productos.FirstOrDefault(p => p.Id == item.ProductoId);
                if (producto is null || !producto.Disponible)
                {
                    continue;
                }

                item.Nombre = producto.Nombre;
                item.ImagenUrl = producto.ImagenUrl;
                item.Precio = producto.Precio;
                item.StockDisponible = producto.Stock;
                item.Cantidad = Math.Min(item.Cantidad, producto.Stock);

                if (item.Cantidad > 0)
                {
                    actualizados.Add(item);
                }
            }

            if (actualizados.Count != items.Count || actualizados.Any(item =>
                    items.Any(original => original.ProductoId == item.ProductoId && original.Cantidad != item.Cantidad)))
            {
                _carrito.Guardar(actualizados);
            }

            return actualizados;
        }

        private IActionResult Respuesta(bool ok, string mensaje)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Content evita el serializador de pipe que falla con TestServer/.NET 10.
                var json = JsonSerializer.Serialize(new { ok, mensaje, cantidad = _carrito.Contar() });
                return Content(json, "application/json");
            }

            TempData[ok ? "Mensaje" : "Error"] = mensaje;
            var referer = Request.Headers.Referer.ToString();
            var destino = Url.IsLocalUrl(referer) ? referer : Url.Action("Index", "Home")!;
            return Redirect(destino);
        }

        private static string GenerarCodigo()
        {
            return $"CA-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        }
    }
}
