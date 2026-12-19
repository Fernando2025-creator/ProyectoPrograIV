using System.Net;
using System.Text.RegularExpressions;
using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CafeteriaMVC.Tests;

public class IntegrationTests : IClassFixture<CafeteriaWebApplicationFactory>
{
    private readonly CafeteriaWebApplicationFactory _factory;

    public IntegrationTests(CafeteriaWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Catalogo_MuestraLosProductosSembrados()
    {
        var client = CreateClient();
        var html = Decode(await client.GetStringAsync("/"));

        var nombresEsperados = new[]
        {
            "Espresso",
            "Capuchino",
            "Latte Vainilla",
            "Mocha",
            "Cold Brew",
            "Frappé de Caramelo",
            "Iced Matcha",
            "Americano Helado"
        };

        foreach (var nombre in nombresEsperados)
        {
            Assert.Contains(nombre, html);
        }

        Assert.True(CountProductCards(html) >= 8);
    }

    [Fact]
    public async Task BusquedaPorNombre_DevuelveSoloMatcha()
    {
        var client = CreateClient();
        var html = Decode(await client.GetStringAsync("/Home/Index?busqueda=matcha"));

        Assert.Equal(1, CountProductCards(html));
        Assert.Contains("Iced Matcha", html);
    }

    [Fact]
    public async Task FiltroPorCategoria_DevuelveCuatroBebidasFrias()
    {
        var client = CreateClient();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var categoriaId = await db.Categorias
            .Where(c => c.Nombre == "Bebidas Frías")
            .Select(c => c.Id)
            .FirstAsync();

        var html = Decode(await client.GetStringAsync($"/Home/Index?categoriaId={categoriaId}"));

        Assert.Equal(4, CountProductCards(html));
    }

    [Fact]
    public async Task DetalleProducto_MuestraPrecioConIva()
    {
        var client = CreateClient();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var productoId = await db.Productos.Select(p => p.Id).FirstAsync();

        var response = await client.GetAsync($"/Home/Details/{productoId}");
        var html = Decode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("IVA (3%)", html);
        Assert.Contains("Subtotal:", html);
        Assert.Contains("Bs ", html);
    }

    [Fact]
    public async Task DetalleProductoInexistente_Devuelve404()
    {
        var client = CreateClient();

        var response = await client.GetAsync("/Home/Details/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Productos_SinSesion_RedirigeAlLogin()
    {
        var client = CreateClient(allowRedirects: false);

        var response = await client.GetAsync("/Productos");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task LoginAdmin_PermiteAccederAlPanel()
    {
        var client = CreateClient(allowRedirects: false);

        await LoginAsync(client, SeedData.AdminEmail, SeedData.AdminPassword);

        var response = await client.GetAsync("/Productos");
        var html = Decode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Nuevo producto", html);
    }

    [Fact]
    public async Task ClienteAutenticado_NoPuedeAccederAlPanelAdmin()
    {
        var email = $"cliente.qa.{Guid.NewGuid():N}@cafeteria.com";
        const string password = "Cliente123*";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var usuario = new ApplicationUser
            {
                UserName = email,
                Email = email,
                NombreCompleto = "Cliente de Prueba QA",
                EmailConfirmed = true
            };

            var creado = await userManager.CreateAsync(usuario, password);
            Assert.True(creado.Succeeded, string.Join(" | ", creado.Errors.Select(e => e.Description)));

            var rol = await userManager.AddToRoleAsync(usuario, SeedData.RolCliente);
            Assert.True(rol.Succeeded, string.Join(" | ", rol.Errors.Select(e => e.Description)));
        }

        var client = CreateClient(allowRedirects: false);
        await LoginAsync(client, email, password);

        var response = await client.GetAsync("/Productos");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccesoDenegado", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task CrearProducto_ConDatosValidos_LoGuarda()
    {
        var client = CreateClient(allowRedirects: false);
        await LoginAsync(client, SeedData.AdminEmail, SeedData.AdminPassword);

        int categoriaId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            categoriaId = await db.Categorias
                .Where(c => c.Nombre == "Cafés Calientes")
                .Select(c => c.Id)
                .FirstAsync();
        }

        var token = await GetTokenAsync(client, "/Productos/Create");
        var nombre = $"Producto QA {Guid.NewGuid():N}";

        var response = await client.PostAsync("/Productos/Create", Form(
            ("Nombre", nombre),
            ("Descripcion", "Producto creado por la suite automatizada de calidad."),
            ("Precio", "19"),
            ("ImagenUrl", "/images/productos/espresso.svg"),
            ("Disponible", "true"),
            ("CategoriaId", categoriaId.ToString()),
            ("__RequestVerificationToken", token)));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Productos", response.Headers.Location!.ToString());

        using var scopeVerificacion = _factory.Services.CreateScope();
        var dbVerificacion = scopeVerificacion.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var creado = await dbVerificacion.Productos.SingleOrDefaultAsync(p => p.Nombre == nombre);

        Assert.NotNull(creado);
        Assert.Equal(19m, creado!.Precio);
        Assert.Equal(categoriaId, creado.CategoriaId);
    }

    [Fact]
    public async Task CrearProducto_Vacio_MuestraValidacionesEnEspanol()
    {
        var client = CreateClient(allowRedirects: false);
        await LoginAsync(client, SeedData.AdminEmail, SeedData.AdminPassword);

        var token = await GetTokenAsync(client, "/Productos/Create");

        var response = await client.PostAsync("/Productos/Create", Form(
            ("__RequestVerificationToken", token)));

        var html = Decode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("El nombre del producto es obligatorio.", html);
        Assert.Contains("La descripción es obligatoria.", html);
        Assert.Contains("Selecciona una categoría válida.", html);
    }

    [Fact]
    public async Task CategoriaDuplicada_SeRechaza()
    {
        var client = CreateClient(allowRedirects: false);
        await LoginAsync(client, SeedData.AdminEmail, SeedData.AdminPassword);

        var token = await GetTokenAsync(client, "/Categorias/Create");

        var response = await client.PostAsync("/Categorias/Create", Form(
            ("Nombre", "Cafés Calientes"),
            ("Descripcion", "Intento de categoría duplicada."),
            ("__RequestVerificationToken", token)));

        var html = Decode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Ya existe una categoría con este nombre.", html);
    }

    [Fact]
    public async Task EliminarCategoriaConProductos_SeBloquea()
    {
        var client = CreateClient(allowRedirects: false);
        await LoginAsync(client, SeedData.AdminEmail, SeedData.AdminPassword);

        int categoriaId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            categoriaId = await db.Categorias
                .Where(c => c.Productos.Any())
                .Select(c => c.Id)
                .FirstAsync();
        }

        var token = await GetTokenAsync(client, $"/Categorias/Delete/{categoriaId}");

        var response = await client.PostAsync($"/Categorias/Delete/{categoriaId}", Form(
            ("__RequestVerificationToken", token)));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        var listado = Decode(await client.GetStringAsync("/Categorias"));
        Assert.Contains("No puedes eliminar", listado);

        using var scopeVerificacion = _factory.Services.CreateScope();
        var dbVerificacion = scopeVerificacion.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.True(await dbVerificacion.Categorias.AnyAsync(c => c.Id == categoriaId));
    }

    [Fact]
    public async Task Registro_CasillaTerminos_NoUsaValidacionRangeIncompatible()
    {
        var client = CreateClient();
        var html = Decode(await client.GetStringAsync("/Account/Registro"));

        Assert.Contains("AceptaTerminos", html);
        Assert.DoesNotContain("data-val-range", html);
    }

    [Fact]
    public async Task Registro_SinAceptarTerminos_MuestraError()
    {
        var client = CreateClient(allowRedirects: false);
        var token = await GetTokenAsync(client, "/Account/Registro");
        var email = $"cliente.terminos.{Guid.NewGuid():N}@cafeteria.com";

        var response = await client.PostAsync("/Account/Registro", Form(
            ("NombreCompleto", "Cliente Prueba Terminos"),
            ("Email", email),
            ("Password", "Cliente123*"),
            ("ConfirmarPassword", "Cliente123*"),
            ("AceptaTerminos", "false"),
            ("__RequestVerificationToken", token)));

        var html = Decode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Debes aceptar", html);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Null(await userManager.FindByEmailAsync(email));
    }

    [Fact]
    public async Task Registro_ConTerminosAceptados_CreaCliente()
    {
        var client = CreateClient(allowRedirects: false);
        var token = await GetTokenAsync(client, "/Account/Registro");
        var email = $"cliente.registro.{Guid.NewGuid():N}@cafeteria.com";

        var response = await client.PostAsync("/Account/Registro", Form(
            ("NombreCompleto", "Cliente Registro QA"),
            ("Email", email),
            ("Password", "Cliente123*"),
            ("ConfirmarPassword", "Cliente123*"),
            ("AceptaTerminos", "true"),
            ("__RequestVerificationToken", token)));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var usuario = await userManager.FindByEmailAsync(email);

        Assert.NotNull(usuario);
        Assert.True(await userManager.IsInRoleAsync(usuario!, SeedData.RolCliente));
    }

    [Fact]
    public async Task Login_NoMuestraCredencialesDemo()
    {
        var client = CreateClient();
        var html = Decode(await client.GetStringAsync("/Account/Login"));

        Assert.DoesNotContain("admin@cafeteria.com", html);
        Assert.DoesNotContain("Admin123*", html);
        Assert.DoesNotContain("Cuenta demo", html);
        Assert.DoesNotContain("usarCredenciales", html);
    }

    [Fact]
    public async Task Carrito_AgregarProducto_DevuelveJsonYResumen()
    {
        var client = CreateClient();

        int productoId;
        string nombre;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var producto = await db.Productos
                .Where(p => p.Disponible && p.Stock > 0)
                .OrderBy(p => p.Id)
                .FirstAsync();
            productoId = producto.Id;
            nombre = producto.Nombre;
        }

        var token = await GetTokenAsync(client, "/");
        var respuesta = await PostAjaxAsync(client, "/Carrito/Agregar", Form(
            ("id", productoId.ToString()),
            ("cantidad", "2"),
            ("__RequestVerificationToken", token)));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var json = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("\"ok\":true", json);
        Assert.Contains("\"cantidad\":2", json);

        var html = Decode(await client.GetStringAsync("/Carrito/Index"));
        Assert.Contains(nombre, html);
        Assert.Contains("Bs", html);
        Assert.Contains("unidades", html);
    }

    [Fact]
    public async Task Checkout_Confirmado_DescuenteStockYVacieElCarrito()
    {
        var client = CreateClient(allowRedirects: false);

        int productoId;
        int stockInicial;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var producto = await db.Productos
                .Where(p => p.Disponible && p.Stock >= 3)
                .OrderBy(p => p.Id)
                .FirstAsync();
            productoId = producto.Id;
            stockInicial = producto.Stock;
        }

        var tokenCatalogo = await GetTokenAsync(client, "/");
        var agregado = await PostAjaxAsync(client, "/Carrito/Agregar", Form(
            ("id", productoId.ToString()),
            ("cantidad", "2"),
            ("__RequestVerificationToken", tokenCatalogo)));
        Assert.Contains("\"ok\":true", await agregado.Content.ReadAsStringAsync());

        var tokenCheckout = await GetTokenAsync(client, "/Carrito/Checkout");
        var response = await client.PostAsync("/Carrito/Checkout", Form(
            ("Nombre", "Cliente Checkout QA"),
            ("Email", "checkout.qa@cafeteria.com"),
            ("Telefono", ""),
            ("Notas", "Sin azúcar"),
            ("MetodoPago", "Retiro en tienda"),
            ("__RequestVerificationToken", tokenCheckout)));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var ubicacion = response.Headers.Location!.ToString();
        Assert.Contains("/Carrito/Confirmacion/", ubicacion);

        var coincideId = Regex.Match(ubicacion, @"/(\d+)$");
        Assert.True(coincideId.Success, "La redirección no incluyó el id del pedido.");
        var pedidoId = int.Parse(coincideId.Groups[1].Value);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pedido = await db.Pedidos
                .Include(p => p.Detalles)
                .AsNoTracking()
                .FirstAsync(p => p.Id == pedidoId);

            Assert.Single(pedido.Detalles);
            Assert.Equal(productoId, pedido.Detalles.First().ProductoId);
            Assert.Equal(2, pedido.Detalles.First().Cantidad);
            Assert.StartsWith("CA-", pedido.Codigo);
            Assert.Equal("Retiro en tienda", pedido.MetodoPago);

            var stockFinal = await db.Productos
                .Where(p => p.Id == productoId)
                .Select(p => p.Stock)
                .SingleAsync();
            Assert.Equal(stockInicial - 2, stockFinal);
        }

        var htmlCarrito = Decode(await client.GetStringAsync("/Carrito/Index"));
        Assert.Contains("Tu carrito está vacío", htmlCarrito);
    }

    [Fact]
    public async Task Carrito_ProductoSinStock_DevuelveError()
    {
        var client = CreateClient();

        int productoId;
        int categoriaId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            categoriaId = await db.Categorias.Select(c => c.Id).FirstAsync();
            var producto = new Producto
            {
                Nombre = $"Sin stock QA {Guid.NewGuid():N}",
                Descripcion = "Producto temporal sin inventario para la prueba.",
                Precio = 10m,
                ImagenUrl = "/images/productos/placeholder.svg",
                Disponible = true,
                Stock = 0,
                CategoriaId = categoriaId
            };
            db.Productos.Add(producto);
            await db.SaveChangesAsync();
            productoId = producto.Id;
        }

        try
        {
            var token = await GetTokenAsync(client, "/");
            var respuesta = await PostAjaxAsync(client, "/Carrito/Agregar", Form(
                ("id", productoId.ToString()),
                ("cantidad", "1"),
                ("__RequestVerificationToken", token)));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var json = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("\"ok\":false", json);
            Assert.Contains("disponible", json);
        }
        finally
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var temporal = await db.Productos.FindAsync(productoId);
            if (temporal is not null)
            {
                db.Productos.Remove(temporal);
                await db.SaveChangesAsync();
            }
        }
    }

    [Fact]
    public async Task Checkout_SinCarrito_RedirigeAlCarrito()
    {
        var client = CreateClient(allowRedirects: false);

        var response = await client.GetAsync("/Carrito/Checkout");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Carrito", response.Headers.Location!.ToString());
        Assert.DoesNotContain("Checkout", response.Headers.Location!.ToString());
    }

    private static async Task<HttpResponseMessage> PostAjaxAsync(
        HttpClient client,
        string url,
        FormUrlEncodedContent content)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");
        return await client.SendAsync(request);
    }

    private HttpClient CreateClient(bool allowRedirects = true)
    {
        return _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = allowRedirects,
            HandleCookies = true
        });
    }

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        var token = await GetTokenAsync(client, "/Account/Login");

        var response = await client.PostAsync("/Account/Login", Form(
            ("Email", email),
            ("Password", password),
            ("RememberMe", "false"),
            ("__RequestVerificationToken", token)));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task<string> GetTokenAsync(HttpClient client, string url)
    {
        var html = await client.GetStringAsync(url);
        return ExtractToken(html);
    }

    private static string ExtractToken(string html)
    {
        var input = Regex.Match(
            html,
            "<input[^>]*name=\"__RequestVerificationToken\"[^>]*>",
            RegexOptions.IgnoreCase);

        Assert.True(input.Success, "No se encontró el campo antiforgery en el HTML.");

        var value = Regex.Match(input.Value, "value=\"([^\"]+)\"", RegexOptions.IgnoreCase);
        Assert.True(value.Success, "No se encontró el valor del token antiforgery.");

        return value.Groups[1].Value;
    }

    private static FormUrlEncodedContent Form(params (string Key, string Value)[] values)
    {
        return new FormUrlEncodedContent(values.ToDictionary(v => v.Key, v => v.Value));
    }

    // Razor codifica los caracteres no ASCII como entidades HTML (p. ej. Frapp&#xE9;).
    private static string Decode(string html) => WebUtility.HtmlDecode(html);

    private static int CountProductCards(string html)
    {
        return Regex.Matches(html, "<article class=\"product-card", RegexOptions.IgnoreCase).Count;
    }
}
