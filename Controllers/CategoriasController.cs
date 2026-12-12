using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categorias = await _context.Categorias
                .Include(c => c.Productos)
                .OrderBy(c => c.Nombre)
                .AsNoTracking()
                .ToListAsync();

            return View(categorias);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .Include(c => c.Productos.OrderBy(p => p.Nombre))
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        public IActionResult Create()
        {
            return View(new Categoria());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] Categoria categoria)
        {
            await ValidarNombreUnicoAsync(categoria);

            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            categoria.Nombre = categoria.Nombre.Trim();
            categoria.Descripcion = string.IsNullOrWhiteSpace(categoria.Descripcion)
                ? null
                : categoria.Descripcion.Trim();

            _context.Add(categoria);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"La categoría \"{categoria.Nombre}\" se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion")] Categoria categoria)
        {
            if (id != categoria.Id)
            {
                return NotFound();
            }

            await ValidarNombreUnicoAsync(categoria);

            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            var categoriaDb = await _context.Categorias.FindAsync(id);
            if (categoriaDb is null)
            {
                return NotFound();
            }

            categoriaDb.Nombre = categoria.Nombre.Trim();
            categoriaDb.Descripcion = string.IsNullOrWhiteSpace(categoria.Descripcion)
                ? null
                : categoria.Descripcion.Trim();

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"La categoría \"{categoriaDb.Nombre}\" se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria is null)
            {
                return NotFound();
            }

            if (categoria.Productos.Count > 0)
            {
                TempData["Error"] = $"No puedes eliminar \"{categoria.Nombre}\" porque tiene {categoria.Productos.Count} producto(s) asociado(s). Mueve o elimina esos productos primero.";
                return RedirectToAction(nameof(Index));
            }

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"La categoría \"{categoria.Nombre}\" se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidarNombreUnicoAsync(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return;
            }

            var nombre = categoria.Nombre.Trim();
            var existe = await _context.Categorias
                .AnyAsync(c => c.Nombre == nombre && c.Id != categoria.Id);

            if (existe)
            {
                ModelState.AddModelError(nameof(Categoria.Nombre),
                    "Ya existe una categoría con este nombre.");
            }
        }
    }
}
