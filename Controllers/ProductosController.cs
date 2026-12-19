using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .OrderBy(p => p.Categoria!.Nombre)
                .ThenBy(p => p.Nombre)
                .AsNoTracking()
                .ToListAsync();

            return View(productos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        public async Task<IActionResult> Create()
        {
            if (!await _context.Categorias.AnyAsync())
            {
                TempData["Error"] = "Primero debes crear al menos una categoría para poder registrar productos.";
                return RedirectToAction("Create", "Categorias");
            }

            await CargarCategoriasAsync();
            return View(new Producto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Descripcion,Precio,ImagenUrl,Disponible,Stock,CategoriaId")] Producto producto)
        {
            await ValidarCategoriaAsync(producto);

            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(producto.CategoriaId);
                return View(producto);
            }

            LimpiarCampos(producto);

            _context.Add(producto);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"El producto \"{producto.Nombre}\" se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            await CargarCategoriasAsync(producto.CategoriaId);
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Nombre,Descripcion,Precio,ImagenUrl,Disponible,Stock,CategoriaId")] Producto producto)
        {
            if (id != producto.Id)
            {
                return NotFound();
            }

            await ValidarCategoriaAsync(producto);

            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(producto.CategoriaId);
                return View(producto);
            }

            var productoDb = await _context.Productos.FindAsync(id);
            if (productoDb is null)
            {
                return NotFound();
            }

            LimpiarCampos(producto);

            productoDb.Nombre = producto.Nombre;
            productoDb.Descripcion = producto.Descripcion;
            productoDb.Precio = producto.Precio;
            productoDb.ImagenUrl = producto.ImagenUrl;
            productoDb.Disponible = producto.Disponible;
            productoDb.Stock = producto.Stock;
            productoDb.CategoriaId = producto.CategoriaId;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"El producto \"{productoDb.Nombre}\" se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"El producto \"{producto.Nombre}\" se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCategoriasAsync(int? categoriaId = null)
        {
            var categorias = await _context.Categorias
                .OrderBy(c => c.Nombre)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", categoriaId);
        }

        private async Task ValidarCategoriaAsync(Producto producto)
        {
            if (producto.CategoriaId <= 0)
            {
                return;
            }

            var existe = await _context.Categorias.AnyAsync(c => c.Id == producto.CategoriaId);
            if (!existe)
            {
                ModelState.AddModelError(nameof(Producto.CategoriaId),
                    "La categoría seleccionada no existe.");
            }
        }

        private static void LimpiarCampos(Producto producto)
        {
            producto.Nombre = producto.Nombre.Trim();
            producto.Descripcion = producto.Descripcion.Trim();
            producto.ImagenUrl = string.IsNullOrWhiteSpace(producto.ImagenUrl)
                ? "/images/productos/placeholder.svg"
                : producto.ImagenUrl.Trim();
        }
    }
}
