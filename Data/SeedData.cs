using CafeteriaMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Data
{
    public static class SeedData
    {
        public const string RolAdmin = "Admin";
        public const string RolCliente = "Cliente";
        public const string AdminEmail = "admin@cafeteria.com";
        public const string AdminPassword = "Admin123*";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await AsegurarRolAsync(roleManager, RolAdmin);
            await AsegurarRolAsync(roleManager, RolCliente);

            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    NombreCompleto = "Administrador Café Aurora",
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(admin, AdminPassword);
                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException(
                        "No se pudo crear el usuario administrador: " +
                        string.Join(" | ", resultado.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, RolAdmin))
            {
                await userManager.AddToRoleAsync(admin, RolAdmin);
            }

            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new Categoria
                    {
                        Nombre = "Cafés Calientes",
                        Descripcion = "Espresso, capuchino, latte y todas las bebidas preparadas con grano recién tostado."
                    },
                    new Categoria
                    {
                        Nombre = "Bebidas Frías",
                        Descripcion = "Cold brew, frappés y bebidas heladas para refrescarte en cualquier momento del día."
                    });

                await context.SaveChangesAsync();
            }

            if (!await context.Productos.AnyAsync())
            {
                var calientes = await context.Categorias
                    .FirstAsync(c => c.Nombre == "Cafés Calientes");
                var frias = await context.Categorias
                    .FirstAsync(c => c.Nombre == "Bebidas Frías");

                context.Productos.AddRange(
                    new Producto
                    {
                        Nombre = "Espresso",
                        Descripcion = "Un shot intenso de café boliviano, con notas de cacao y avellana. Puro carácter en cada sorbo.",
                        Precio = 12,
                        ImagenUrl = "/images/productos/espresso.svg",
                        Disponible = true,
                        Stock = 18,
                        CategoriaId = calientes.Id
                    },
                    new Producto
                    {
                        Nombre = "Capuchino",
                        Descripcion = "Espresso con leche vaporizada y una generosa corona de espuma cremosa. El equilibrio perfecto.",
                        Precio = 18,
                        ImagenUrl = "/images/productos/capuchino.svg",
                        Disponible = true,
                        Stock = 12,
                        CategoriaId = calientes.Id
                    },
                    new Producto
                    {
                        Nombre = "Latte Vainilla",
                        Descripcion = "Leche sedosa, espresso suave y un toque de vainilla de Madagascar. Dulce, cálido y reconfortante.",
                        Precio = 22,
                        ImagenUrl = "/images/productos/latte-vainilla.svg",
                        Disponible = true,
                        Stock = 9,
                        CategoriaId = calientes.Id
                    },
                    new Producto
                    {
                        Nombre = "Mocha",
                        Descripcion = "La unión de espresso, chocolate amargo y leche vaporizada, coronada con crema batida y cacao.",
                        Precio = 25,
                        ImagenUrl = "/images/productos/mocha.svg",
                        Disponible = true,
                        Stock = 7,
                        CategoriaId = calientes.Id
                    },
                    new Producto
                    {
                        Nombre = "Cold Brew",
                        Descripcion = "Café extraído en frío durante 18 horas. Suave, con baja acidez y un final dulce natural.",
                        Precio = 20,
                        ImagenUrl = "/images/productos/cold-brew.svg",
                        Disponible = true,
                        Stock = 15,
                        CategoriaId = frias.Id
                    },
                    new Producto
                    {
                        Nombre = "Frappé de Caramelo",
                        Descripcion = "Café helado batido con caramelo, leche y hielo, cubierto con crema y un hilo de salsa de caramelo.",
                        Precio = 28,
                        ImagenUrl = "/images/productos/frappe-caramelo.svg",
                        Disponible = true,
                        Stock = 6,
                        CategoriaId = frias.Id
                    },
                    new Producto
                    {
                        Nombre = "Iced Matcha",
                        Descripcion = "Matcha ceremonial batido con leche fría y hielo. Vegetal, fresco y ligeramente dulce.",
                        Precio = 26,
                        ImagenUrl = "/images/productos/iced-matcha.svg",
                        Disponible = true,
                        Stock = 11,
                        CategoriaId = frias.Id
                    },
                    new Producto
                    {
                        Nombre = "Americano Helado",
                        Descripcion = "Doble espresso sobre hielo y agua fría. Limpio, intenso y perfecto para los días de calor.",
                        Precio = 15,
                        ImagenUrl = "/images/productos/americano-helado.svg",
                        Disponible = true,
                        Stock = 14,
                        CategoriaId = frias.Id
                    });

                await context.SaveChangesAsync();
            }
        }

        private static async Task AsegurarRolAsync(RoleManager<IdentityRole> roleManager, string rol)
        {
            if (await roleManager.RoleExistsAsync(rol))
            {
                return;
            }

            var resultado = await roleManager.CreateAsync(new IdentityRole(rol));
            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el rol '{rol}': " +
                    string.Join(" | ", resultado.Errors.Select(e => e.Description)));
            }
        }
    }
}


