using System.Diagnostics;
using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using CafeteriaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? busqueda, int? categoriaId)
        {
            var consulta = _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .AsQueryable();

            if (categoriaId.HasValue)
            {
                consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                consulta = consulta.Where(p =>
                    p.Nombre.Contains(termino) || p.Descripcion.Contains(termino));
            }

            var modelo = new CatalogoViewModel
            {
                Productos = await consulta
                    .OrderByDescending(p => p.Disponible)
                    .ThenBy(p => p.Nombre)
                    .ToListAsync(),
                Categorias = await _context.Categorias
                    .AsNoTracking()
                    .OrderBy(c => c.Nombre)
                    .ToListAsync(),
                CategoriaId = categoriaId,
                Busqueda = busqueda?.Trim(),
                TotalProductos = await _context.Productos.CountAsync()
            };

            return View(modelo);
        }

        public async Task<IActionResult> Details(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return NotFound();
            }

            ViewBag.Relacionados = await _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .Where(p => p.CategoriaId == producto.CategoriaId
                            && p.Id != producto.Id
                            && p.Disponible)
                .OrderBy(p => p.Nombre)
                .Take(3)
                .ToListAsync();

            return View(producto);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
