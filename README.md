# ☕ Café Aurora — Cafetería Artesanal (ASP.NET Core MVC)

Aplicación web desarrollada con **ASP.NET Core 8 MVC**, **Entity Framework Core 8** y **ASP.NET Core Identity** para la gestión y exhibición del catálogo de una cafetería artesanal.

El sistema resuelve dos necesidades:

1. **Catálogo público** para clientes: explorar la carta, filtrar por categoría, buscar por nombre/descripción y ver el detalle de cada bebida con su desglose de IVA.
2. **Panel de administración** protegido por roles: CRUD completo de categorías y productos, control de disponibilidad y de imágenes.

> Proyecto académico — Programación IV.

---

## Tabla de contenidos

- [Características](#características)
- [Stack tecnológico](#stack-tecnológico)
- [Requisitos previos](#requisitos-previos)
- [Puesta en marcha](#puesta-en-marcha)
- [Credenciales de demostración](#credenciales-de-demostración)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Arquitectura](#arquitectura)
- [Modelo de dominio](#modelo-de-dominio)
- [Base de datos](#base-de-datos)
- [Migraciones y datos semilla](#migraciones-y-datos-semilla)
- [Seguridad](#seguridad)
- [Localización y moneda](#localización-y-moneda)
- [Rutas y endpoints](#rutas-y-endpoints)
- [Detalle de los controladores](#detalle-de-los-controladores)
- [Capa de presentación](#capa-de-presentación)
- [Configuración](#configuración)
- [Pruebas automatizadas](#pruebas-automatizadas)
- [Plan de calidad](#plan-de-calidad)
- [Comandos útiles](#comandos-útiles)
- [Solución de problemas](#solución-de-problemas)
- [Alcance y limitaciones](#alcance-y-limitaciones)
- [Mejoras futuras](#mejoras-futuras)

---

## Características

### Catálogo público

- Página de inicio tipo *landing* con hero, franja de beneficios y catálogo.
- **Filtro por categoría** mediante *pills* enlazables (sin JavaScript).
- **Búsqueda** por nombre y descripción vía `GET` (`?busqueda=...`), combinable con el filtro de categoría.
- Ordenamiento: productos disponibles primero, luego por nombre.
- Tarjetas de producto con imagen, categoría, descripción, precio y estado **Agotado**.
- Página de detalle con migas de pan, precio, **desglose de IVA (3%)** y hasta 3 productos relacionados de la misma categoría.
- Estado vacío amigable cuando la búsqueda no arroja resultados.
- Todo el contenido se sirve desde la base de datos; no hay productos *hardcodeados* en las vistas.

### Autenticación y autorización

- Registro e inicio de sesión con **ASP.NET Core Identity**.
- Dos roles: **Admin** y **Cliente**.
- El registro público crea siempre usuarios con rol **Cliente**.
- Contraseñas con hash, bloqueo por intentos fallidos y protección CSRF en todos los `POST`.
- Redirección segura post-login (solo URLs locales).
- Mensajes de error de Identity traducidos al español.

### Panel de administración

- **Categorías**: listar, ver, crear, editar y eliminar.
  - Nombre único (validado en aplicación **y** con índice único en BD).
  - No se puede eliminar una categoría que tenga productos asociados.
- **Productos**: listar, ver, crear, editar y eliminar.
  - Selector de categoría cargado en `ViewBag`.
  - Validación de existencia de la categoría seleccionada.
  - Imagen por defecto (`placeholder.svg`) si se deja la URL vacía.
  - No permite crear productos si no existe ninguna categoría.
- Mensajes *flash* de éxito/error vía `TempData`, con autocierre a los 6,5 s.

### UI/UX

- Bootstrap 5 + Bootstrap Icons (locales, sin CDN).
- Tipografías **Fraunces** y **Manrope** desde Google Fonts.
- Hoja de estilos propia (~1.700 líneas) con paleta café/crema, diseño responsive.
- *Fallback* automático de imágenes: si una URL falla, se muestra el placeholder.
- Atributos de accesibilidad: `aria-label`, `role`, `visually-hidden`, `aria-current`.
- HTML semántico y soporte de modo responsive desde 320 px.

---

## Stack tecnológico

| Componente | Versión / Detalle |
|---|---|
| Framework | ASP.NET Core MVC — `net8.0` |
| ORM | Entity Framework Core 8.0.34 |
| Base de datos | SQL Server / LocalDB |
| Autenticación | ASP.NET Core Identity 8.0.34 |
| Proveedor EF | `Microsoft.EntityFrameworkCore.SqlServer` |
| Herramientas | `dotnet-ef` 8.0.34 (herramienta local) |
| Frontend | Bootstrap 5, Bootstrap Icons, jQuery, jQuery Validation |
| Pruebas | xUnit 2.5.3, `Microsoft.AspNetCore.Mvc.Testing` 8.0.34, coverlet.collector 6.0.0 |
| Lenguaje | C# 12 (nullable e *implicit usings* habilitados) |
| Zona horaria/cultura | `es-BO` |

Dependencias declaradas en `CafeteriaMVC.csproj`:

```xml
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="8.0.34" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.34" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.34" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.34" />
```

---

## Requisitos previos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) o superior (el proyecto apunta a `net8.0`).
- **SQL Server LocalDB** (incluido con Visual Studio) o una instancia de SQL Server accesible. LocalDB también es necesario para las pruebas de integración.
- Visual Studio 2022 (recomendado), VS Code o JetBrains Rider.
- Git.

Verificar el entorno:

```bash
dotnet --version
sqllocaldb info
```

---

## Puesta en marcha

```bash
# 1. Clonar el repositorio
git clone https://github.com/Fernando2025-creator/ProyectoPrograIV.git
cd ProyectoPrograIV

# 2. Restaurar dependencias
dotnet restore

# 3. Restaurar la herramienta local de EF Core
dotnet tool restore

# 4. Crear/actualizar la base de datos (opcional: la app lo hace al arrancar)
dotnet ef database update

# 5. Ejecutar
dotnet run

# 6. Ejecutar las pruebas automatizadas (opcional)
dotnet test CafeteriaMVC.sln
```

La aplicación queda disponible en:

- `http://localhost:5108` (perfil `http`)
- `http://localhost:14097` (perfil `IIS Express`)

> La base de datos se crea y se siembra **automáticamente** al iniciar la aplicación (ver [`SeedData`](#migraciones-y-datos-semilla)), por lo que el paso 4 es opcional.

---

## Credenciales de demostración

El *seeding* crea un administrador por defecto:

| Campo | Valor |
|---|---|
| Correo | `admin@cafeteria.com` |
| Contraseña | `Admin123*` |
| Rol | `Admin` |

La pantalla de login incluye un botón **“Usar”** que rellena estas credenciales para facilitar la revisión del proyecto.

Los usuarios registrados desde la interfaz se crean con rol **Cliente**, que solo tiene acceso al catálogo.

> ⚠️ En un entorno real, estas credenciales deben cambiarse o eliminarse.

---

## Estructura del proyecto

```
ProyectoPrograIV/
├── .config/
│   └── dotnet-tools.json          # Herramienta local dotnet-ef 8.0.34
├── Controllers/
│   ├── AccountController.cs       # Login, registro, logout, acceso denegado
│   ├── CategoriasController.cs    # CRUD de categorías (solo Admin)
│   ├── HomeController.cs          # Catálogo público, detalle y error
│   └── ProductosController.cs     # CRUD de productos (solo Admin)
├── Data/
│   ├── ApplicationDbContext.cs    # DbContext + configuración Fluent API
│   └── SeedData.cs                # Roles, admin y catálogo inicial
├── Helpers/
│   └── Moneda.cs                  # Formato Bs, subtotal e IVA 3%
├── Migrations/
│   ├── 20261211164945_InitialCreate.cs
│   ├── 20261211164945_InitialCreate.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
├── Models/
│   ├── ApplicationUser.cs         # IdentityUser + NombreCompleto
│   ├── Categoria.cs
│   ├── ErrorViewModel.cs
│   └── Producto.cs
├── ViewModels/
│   ├── CatalogoViewModel.cs
│   ├── LoginViewModel.cs
│   └── RegistroViewModel.cs
├── Views/
│   ├── Account/                   # Login, Registro, AccesoDenegado
│   ├── Categorias/                # Index, Create, Edit, Details, Delete
│   ├── Home/                      # Index (catálogo), Details, Error
│   ├── Productos/                 # Index, Create, Edit, Details, Delete
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _LoginPartial.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/site.css               # Estilos propios (~1.700 líneas)
│   ├── js/site.js                 # Fallback de imágenes + autocierre de alertas
│   ├── images/productos/*.svg     # 9 ilustraciones SVG
│   ├── lib/                       # Bootstrap, Bootstrap Icons, jQuery, validation
│   └── favicon.ico
├── CafeteriaMVC.Tests/            # Suite de pruebas (xUnit)
│   ├── CafeteriaMVC.Tests.csproj
│   ├── CafeteriaWebApplicationFactory.cs   # LocalDB aislada por ejecución
│   ├── IntegrationTests.cs        # 12 pruebas de integración
│   └── MonedaTests.cs             # 5 pruebas unitarias
├── docs/
│   └── calidad/
│       ├── LEEME.md               # Guía del plan de calidad
│       ├── PlanCalidad.tex        # Documento fuente LaTeX
│       ├── evidencias/            # Salida de dotnet test, TRX y cobertura
│       └── imagenes/              # Capturas de la app y diagramas CU-00 a CU-11
├── appsettings.json
├── appsettings.Development.json
├── CafeteriaMVC.csproj
├── CafeteriaMVC.sln               # Solución con la app y las pruebas
├── Program.cs
└── README.md
```

---

## Arquitectura

Patrón **MVC** clásico en una única capa de aplicación, con acceso a datos vía EF Core.

```
Navegador
   │
   ▼
Routing ({controller}/{action}/{id?})
   │
   ▼
Controller ──► DbContext (EF Core) ──► SQL Server
   │                ▲
   │                └── Identity (UserManager / RoleManager)
   ▼
View (Razor + ViewModel / Model)
```

### Flujo de una petición

1. `Program.cs` construye el contenedor de servicios.
2. `UseRequestLocalization` fija la cultura `es-BO`.
3. `UseAuthentication` / `UseAuthorization` resuelven la cookie `CafeteriaAurora.Auth`.
4. El controlador consulta `ApplicationDbContext` con `AsNoTracking()` en lecturas.
5. Devuelve una vista Razor fuertemente tipada.
6. `_Layout.cshtml` renderiza header, mensajes `TempData`, `@RenderBody()` y footer.

### Decisiones de diseño

| Decisión | Motivo |
|---|---|
| `AsNoTracking()` en consultas de lectura | Rendimiento: el catálogo es solo lectura. |
| `[Bind(...)]` explícito en `POST` | Evita *over-posting* de propiedades no editables. |
| `AsQueryable()` + filtros condicionales | Filtro y búsqueda combinables en una sola consulta SQL. |
| `[Authorize(Roles = "Admin")]` a nivel de controlador | Seguridad por defecto: cualquier acción nueva nace protegida. |
| `ViewBag.Categorias` con `SelectList` | Patrón estándar de scaffolding MVC para *dropdowns*. |
| Validación doble (app + BD) | El índice único de `Categorias.Nombre` respalda la validación de `ModelState`. |
| `public partial class Program { }` | Permite que `WebApplicationFactory<Program>` use la app en pruebas de integración. |

---

## Modelo de dominio

### `Categoria`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `int` | PK, identidad |
| `Nombre` | `string` | Requerido, 3–60 caracteres, **único** |
| `Descripcion` | `string?` | Máx. 250 caracteres, opcional |
| `Productos` | `ICollection<Producto>` | Navegación 1‑N |

### `Producto`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `int` | PK, identidad |
| `Nombre` | `string` | Requerido, 2–80 caracteres |
| `Descripcion` | `string` | Requerido, 10–300 caracteres |
| `Precio` | `decimal` | Rango 1–9.999, `decimal(10,2)` |
| `ImagenUrl` | `string` | Máx. 300; si está vacía → `/images/productos/placeholder.svg` |
| `Disponible` | `bool` | Por defecto `true` |
| `CategoriaId` | `int` | FK requerida, `ON DELETE RESTRICT` |
| `Categoria` | `Categoria?` | Navegación |

### `ApplicationUser`

Hereda de `IdentityUser` y agrega:

| Propiedad | Tipo | Reglas |
|---|---|---|
| `NombreCompleto` | `string` | Requerido, 3–80 caracteres → `nvarchar(80)` |

### ViewModels

| ViewModel | Uso |
|---|---|
| `CatalogoViewModel` | Productos filtrados, lista de categorías, filtro activo, término de búsqueda y total de productos. |
| `LoginViewModel` | Email, contraseña, *recordarme*. |
| `RegistroViewModel` | Nombre completo, email, contraseña, confirmación y aceptación de términos (validada con `[Range(typeof(bool), "true", "true")]`). |

### Relación

`Categoria (1) ──── (N) Producto` — una categoría agrupa muchos productos; un producto pertenece a una sola categoría. El borrado de categorías está restringido a nivel de BD y también se valida en el controlador.

---

## Base de datos

- **Nombre:** `CafeteriaAuroraDb`
- **Motor:** SQL Server / LocalDB
- **Esquema generado:** tablas de Identity + 2 tablas de dominio.

### Diagrama entidad-relación

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : tiene
    AspNetRoles ||--o{ AspNetUserRoles : asigna
    Categorias ||--o{ Productos : agrupa

    AspNetUsers {
        nvarchar(450) Id PK
        nvarchar(80) NombreCompleto
        nvarchar(256) UserName
        nvarchar(256) Email
        bit EmailConfirmed
        nvarchar(max) PasswordHash
        datetimeoffset LockoutEnd
        int AccessFailedCount
    }

    AspNetRoles {
        nvarchar(450) Id PK
        nvarchar(256) Name
        nvarchar(256) NormalizedName
    }

    Categorias {
        int Id PK
        nvarchar(60) Nombre
        nvarchar(250) Descripcion
    }

    Productos {
        int Id PK
        nvarchar(80) Nombre
        nvarchar(300) Descripcion
        decimal(10,2) Precio
        nvarchar(300) ImagenUrl
        bit Disponible
        int CategoriaId FK
    }
```

### Tablas

| Tabla | Descripción |
|---|---|
| `Categorias` | Categorías del menú. |
| `Productos` | Bebidas del catálogo. |
| `AspNetUsers` | Usuarios (incluye `NombreCompleto`). |
| `AspNetRoles` | Roles `Admin` y `Cliente`. |
| `AspNetUserRoles` | Asignación usuario ↔ rol. |
| `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims` | Tablas estándar de Identity. |

### Índices y restricciones

| Nombre | Tabla | Tipo |
|---|---|---|
| `PK_Categorias` | `Categorias` | PK (`Id`) |
| `IX_Categorias_Nombre` | `Categorias` | **Único** |
| `PK_Productos` | `Productos` | PK (`Id`) |
| `IX_Productos_CategoriaId` | `Productos` | No único |
| `FK_Productos_Categorias_CategoriaId` | `Productos` | FK con `ON DELETE RESTRICT` |
| `UserNameIndex` / `EmailIndex` | `AspNetUsers` | Únicos (Identity) |

### Configuración Fluent API (`ApplicationDbContext`)

```csharp
builder.Entity<Categoria>(entity =>
{
    entity.HasIndex(c => c.Nombre).IsUnique();
});

builder.Entity<Producto>(entity =>
{
    entity.Property(p => p.Precio).HasPrecision(10, 2);

    entity.HasOne(p => p.Categoria)
          .WithMany(c => c.Productos)
          .HasForeignKey(p => p.CategoriaId)
          .OnDelete(DeleteBehavior.Restrict);
});
```

---

## Migraciones y datos semilla

### Migración incluida

| Migración | Fecha | Contenido |
|---|---|---|
| `20261211164945_InitialCreate` | — | Tablas de Identity, `Categorias`, `Productos`, índices y FK. |

### `SeedData.InitializeAsync`

Se ejecuta en cada arranque, dentro de un *scope* de servicios, y es **idempotente**:

1. `context.Database.MigrateAsync()` → aplica migraciones pendientes.
2. Crea los roles `Admin` y `Cliente` si no existen.
3. Crea el usuario `admin@cafeteria.com` si no existe y le asegura el rol `Admin`.
4. Si no hay categorías, inserta **Cafés Calientes** y **Bebidas Frías**.
5. Si no hay productos, inserta 8 bebidas (Espresso, Capuchino, Latte Vainilla, Mocha, Cold Brew, Frappé de Caramelo, Iced Matcha, Americano Helado).

Si la creación del admin o de un rol falla, lanza `InvalidOperationException` con el detalle de los errores de Identity.

Constantes expuestas por `SeedData` y reutilizadas por `AccountController`:

```csharp
public const string RolAdmin = "Admin";
public const string RolCliente = "Cliente";
public const string AdminEmail = "admin@cafeteria.com";
public const string AdminPassword = "Admin123*";
```

---

## Seguridad

### ASP.NET Core Identity (`Program.cs`)

| Opción | Valor |
|---|---|
| `Password.RequireDigit` | `true` |
| `Password.RequireLowercase` | `true` |
| `Password.RequireUppercase` | `true` |
| `Password.RequireNonAlphanumeric` | `true` |
| `Password.RequiredLength` | `8` |
| `User.RequireUniqueEmail` | `true` |
| `SignIn.RequireConfirmedAccount` | `false` |
| `Lockout.MaxFailedAccessAttempts` | `5` |
| `Lockout.DefaultLockoutTimeSpan` | `15` minutos |

### Cookie de autenticación

| Opción | Valor |
|---|---|
| Nombre | `CafeteriaAurora.Auth` |
| `LoginPath` | `/Account/Login` |
| `LogoutPath` | `/Account/Logout` |
| `AccessDeniedPath` | `/Account/AccesoDenegado` |
| `ExpireTimeSpan` | 8 horas |
| `SlidingExpiration` | `true` |
| `HttpOnly` | `true` |

### Protecciones aplicadas

- **Autorización por rol:** `CategoriasController` y `ProductosController` están decorados con `[Authorize(Roles = "Admin")]`.
- **CSRF:** todos los `POST` llevan `[ValidateAntiForgeryToken]`; los formularios Razor emiten el token automáticamente.
- **Over-posting:** `[Bind]` limita las propiedades aceptadas desde el cliente.
- **Open redirect:** `RedirectToLocal` valida con `Url.IsLocalUrl` antes de redirigir.
- **Enumeración de usuarios:** el error de login es genérico (“Correo o contraseña incorrectos”).
- **Bloqueo de cuenta:** `lockoutOnFailure: true` en `PasswordSignInAsync`, con mensaje específico al alcanzar el límite.
- **Contraseñas:** nunca se almacenan en texto plano (hash + salt de Identity).
- **XSS:** Razor escapa la salida por defecto (`@Model...`).
- **Secretos:** `appsettings.json` solo contiene la cadena de conexión a LocalDB con autenticación integrada; no hay credenciales en el repositorio.

### Buenas prácticas de producción pendientes

- `UseHttpsRedirection()` y `UseHsts()` solo se activan fuera de `Development`; en producción requiere certificado válido.
- Mover la cadena de conexión a *User Secrets* / variables de entorno.
- Cambiar o eliminar las credenciales de demostración.

---

## Localización y moneda

### Cultura

La aplicación fija la cultura **`es-BO`** como única soportada:

```csharp
var cultura = new CultureInfo("es-BO");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(cultura);
    options.SupportedCultures = new[] { cultura };
    options.SupportedUICultures = new[] { cultura };
});
```

Esto afecta a formatos numéricos, fechas y al formateo de precios en toda la app.

### Helper `Moneda`

`Helpers/Moneda.cs` centraliza la presentación de importes en bolivianos:

| Miembro | Descripción |
|---|---|
| `TasaIva` | `0.03m` (3 %) |
| `Simbolo` | `"Bs"` |
| `Formatear(decimal)` | `Bs 25` (sin decimales) |
| `FormatearConCentavos(decimal)` | `Bs 24.27` |
| `Subtotal(precioConIva)` | `precio / 1.03`, redondeado a 2 decimales |
| `Iva(precioConIva)` | `precio - subtotal`, redondeado a 2 decimales |

> Los precios almacenados **ya incluyen** el IVA; el helper lo desglosa para mostrarlo en el detalle del producto.

Está disponible en todas las vistas gracias a `Views/_ViewImports.cshtml`:

```cshtml
@using CafeteriaMVC.Helpers
```

---

## Rutas y endpoints

Convención por defecto: `{controller=Home}/{action=Index}/{id?}`.

### Catálogo (anónimo)

| Método | Ruta | Acción | Descripción |
|---|---|---|---|
| `GET` | `/` | `Home.Index` | Catálogo con filtros `?categoriaId=&busqueda=` |
| `GET` | `/Home/Index` | `Home.Index` | Ídem |
| `GET` | `/Home/Details/{id}` | `Home.Details` | Detalle del producto |
| `GET` | `/Home/Error` | `Home.Error` | Página de error (solo producción) |

### Cuenta (anónimo)

| Método | Ruta | Acción |
|---|---|---|
| `GET` | `/Account/Login` | Formulario de login |
| `POST` | `/Account/Login` | Autenticación |
| `GET` | `/Account/Registro` | Formulario de registro |
| `POST` | `/Account/Registro` | Alta de cliente |
| `POST` | `/Account/Logout` | Cierre de sesión |
| `GET` | `/Account/AccesoDenegado` | Acceso denegado |

### Categorías (solo `Admin`)

| Método | Ruta | Acción |
|---|---|---|
| `GET` | `/Categorias` | Listado |
| `GET` | `/Categorias/Details/{id}` | Detalle |
| `GET` | `/Categorias/Create` | Formulario de alta |
| `POST` | `/Categorias/Create` | Crear |
| `GET` | `/Categorias/Edit/{id}` | Formulario de edición |
| `POST` | `/Categorias/Edit/{id}` | Actualizar |
| `GET` | `/Categorias/Delete/{id}` | Confirmación de borrado |
| `POST` | `/Categorias/Delete/{id}` | Borrar |

### Productos (solo `Admin`)

| Método | Ruta | Acción |
|---|---|---|
| `GET` | `/Productos` | Listado |
| `GET` | `/Productos/Details/{id}` | Detalle |
| `GET` | `/Productos/Create` | Formulario de alta |
| `POST` | `/Productos/Create` | Crear |
| `GET` | `/Productos/Edit/{id}` | Formulario de edición |
| `POST` | `/Productos/Edit/{id}` | Actualizar |
| `GET` | `/Productos/Delete/{id}` | Confirmación de borrado |
| `POST` | `/Productos/Delete/{id}` | Borrar |

Un usuario anónimo que intente acceder a una ruta `Admin` es redirigido a `/Account/Login?ReturnUrl=...`; un usuario autenticado sin rol `Admin` es enviado a `/Account/AccesoDenegado`.

---

## Detalle de los controladores

### `HomeController`

- Inyecta `ApplicationDbContext`.
- `Index(string? busqueda, int? categoriaId)`
  - `Include(p => p.Categoria)` + `AsNoTracking()`.
  - Aplica filtro por categoría y búsqueda (`Contains` sobre nombre y descripción, término recortado).
  - Ordena por `Disponible DESC`, luego por `Nombre`.
  - Carga categorías ordenadas y el total de productos para el hero.
- `Details(int id)`
  - Devuelve `NotFound()` si el producto no existe.
  - Carga hasta 3 relacionados de la misma categoría que estén disponibles (vía `ViewBag.Relacionados`).
- `Error()` con `[ResponseCache(NoStore = true)]` y `RequestId` para diagnóstico.

### `AccountController`

- `[AllowAnonymous]` a nivel de clase.
- `Login` (GET): si ya hay sesión, redirige al catálogo; guarda `ReturnUrl` en `ViewData`.
- `Login` (POST): `PasswordSignInAsync` con `lockoutOnFailure: true`; distingue cuenta bloqueada de credenciales inválidas; registra el acceso con `ILogger`.
- `Registro` (POST):
  - Verifica email duplicado antes de crear.
  - Crea `ApplicationUser` con `UserName = Email`, `EmailConfirmed = true`.
  - Asigna rol `Cliente` e inicia sesión automáticamente.
  - Traduce los códigos de error de Identity (`DuplicateEmail`, `PasswordTooShort`, etc.) al español.
- `Logout` (POST): cierra sesión y devuelve al catálogo con mensaje.
- `AccesoDenegado` (GET): vista informativa.
- `RedirectToLocal`: protege contra *open redirect*.

### `CategoriasController`

- `Index`: categorías con sus productos incluidos, ordenadas por nombre.
- `Details`: `Include` de productos ordenados por nombre.
- `Create` / `Edit`: `[Bind("Nombre,Descripcion")]` / `[Bind("Id,Nombre,Descripcion")]`.
  - `ValidarNombreUnicoAsync` comprueba duplicados excluyendo el propio Id.
  - Recorta espacios; convierte descripción vacía en `null`.
  - En `Edit` se actualiza una entidad **rastreada** (`FindAsync`) en lugar de adjuntar el modelo.
- `Delete` / `DeleteConfirmed`: bloquea el borrado si la categoría tiene productos y muestra el conteo en el mensaje de error.

### `ProductosController`

- `Index`: ordena por nombre de categoría y luego por nombre de producto.
- `Create` (GET): exige al menos una categoría; si no existe, redirige a `Categorias/Create` con mensaje.
- `CargarCategoriasAsync(int? categoriaId)`: llena `ViewBag.Categorias` con `SelectList` ordenado y preselecciona la categoría actual.
- `ValidarCategoriaAsync`: verifica que `CategoriaId` exista en BD.
- `LimpiarCampos`: recorta nombre/descripción/URL y aplica el placeholder si la URL está vacía.
- `Edit` (POST): `FindAsync` del original y copia campo a campo (evita modificar `Id` o propiedades de auditoría).
- `Delete` / `DeleteConfirmed`: borrado físico con `Remove`.

---

## Capa de presentación

### `_Layout.cshtml`

- Header con *navbar* responsive: **Catálogo** siempre visible; **Categorías** y **Productos** solo para `Admin`.
- Detección de la sección activa comparando `ViewContext.RouteData` (`controller`/`action`).
- Renderizado de mensajes `TempData["Mensaje"]` y `TempData["Error"]` como alertas Bootstrap autocerrables.
- Footer con horarios, contacto, redes y enlaces contextuales según sesión/rol.
- Título dinámico: `{ViewData["Title"]} · Café Aurora`.
- Incluye Google Fonts, Bootstrap, Bootstrap Icons, `site.css`, `jquery`, `bootstrap.bundle`, `site.js` y la sección opcional `Scripts`.

### `_LoginPartial.cshtml`

- Inyecta `SignInManager<ApplicationUser>`.
- Autenticado: menú desplegable con avatar (inicial del email), badge de rol (`Administrador` / `Cliente`), accesos directos y botón de cierre de sesión (formulario `POST`).
- Anónimo: botones **Iniciar sesión** y **Crear cuenta**.

### `site.js`

- Aplica `/images/productos/placeholder.svg` cuando una imagen `.js-product-img` falla al cargar (con bandera para evitar bucles).
- Cierra automáticamente las alertas `.alert-auto` a los 6.500 ms.

### `site.css`

- Tema propio de ~1.700 líneas: variables de color, hero, tarjetas, panel de administración, formularios de autenticación, footer y utilidades.
- Componentes propios: `.btn-cafe`, `.btn-crema`, `.btn-acento`, `.filter-pill`, `.product-card`, `.badge-soft`, `.empty-state`, `.detail-panel`, etc.

### Recursos estáticos

| Ruta | Contenido |
|---|---|
| `wwwroot/lib/bootstrap` | Bootstrap 5 (CSS + JS bundle) |
| `wwwroot/lib/bootstrap-icons` | Iconos + fuentes `.woff/.woff2` |
| `wwwroot/lib/jquery` | jQuery |
| `wwwroot/lib/jquery-validation*` | Validación cliente |
| `wwwroot/images/productos` | 8 SVG de bebidas + `placeholder.svg` |

---

## Configuración

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CafeteriaAuroraDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

Para usar una instancia de SQL Server distinta, basta con reemplazar la cadena:

```json
"DefaultConnection": "Server=MI_SERVIDOR;Database=CafeteriaAuroraDb;User Id=usuario;Password=clave;TrustServerCertificate=True"
```

Si la cadena no existe, la aplicación lanza `InvalidOperationException` al arrancar (validación temprana en `Program.cs`).

### Entornos

| Entorno | Comportamiento |
|---|---|
| `Development` | Página de error detallada implícita de ASP.NET Core; sin HSTS ni redirección HTTPS forzada. |
| Producción | `UseExceptionHandler("/Home/Error")`, `UseHsts()`, `UseHttpsRedirection()`. |

### `Properties/launchSettings.json`

| Perfil | URL | Entorno |
|---|---|---|
| `http` | `http://localhost:5108` | `Development` |
| `IIS Express` | `http://localhost:14097` | `Development` |

### Pipeline (`Program.cs`)

```
CreateBuilder → ConnectionString → AddDbContext
→ AddIdentity (políticas) → Cookie → Localización es-BO
→ AddControllersWithViews → Build
→ (prod) ExceptionHandler / HSTS / HttpsRedirection
→ UseStaticFiles → UseRequestLocalization → UseRouting
→ UseAuthentication → UseAuthorization
→ MapControllerRoute → SeedData.InitializeAsync → Run
```

---

## Pruebas automatizadas

El repositorio incluye la solución `CafeteriaMVC.sln` con dos proyectos: la aplicación web y `CafeteriaMVC.Tests`.

### Composición de la suite

La suite suma **17 pruebas** —todas correctas en la última ejecución—:

| Archivo | Tipo | Casos |
|---|---|---|
| `CafeteriaMVC.Tests/IntegrationTests.cs` | Integración con `WebApplicationFactory<Program>` | 12 |
| `CafeteriaMVC.Tests/MonedaTests.cs` | Unitarias (xUnit) | 5 |

**Pruebas de integración** (levantan la aplicación en memoria contra LocalDB):

- Catálogo con los 8 productos sembrados.
- Búsqueda `?busqueda=matcha` → solo *Iced Matcha*.
- Filtro `?categoriaId=` → 4 bebidas frías.
- Detalle con subtotal e IVA 3 %.
- Producto inexistente → `404`.
- Ruta `Admin` sin sesión → redirección al login.
- Login del administrador → acceso al panel.
- Cliente autenticado → `/Account/AccesoDenegado`.
- Alta de producto válida → persiste en la base de datos.
- Alta vacía → mensajes de validación en español.
- Categoría duplicada → rechazada.
- Borrado de categoría con productos → bloqueado.

**Pruebas unitarias**: cálculo de subtotal/IVA para tres precios, formato `Bs` y validaciones de `Producto`.

### Aislamiento de la base de datos

`CafeteriaWebApplicationFactory` reemplaza el `ApplicationDbContext` por uno apuntando a una base LocalDB única por ejecución (`CafeteriaAuroraDb_Test_{guid}`), usa el entorno `Development` y elimina la base al liberar la fábrica. Requiere **SQL Server LocalDB** instalado.

### Ejecución

```bash
# Todas las pruebas
dotnet test CafeteriaMVC.sln

# Con reporte de cobertura (coverlet)
dotnet test CafeteriaMVC.sln --collect:"XPlat Code Coverage"
```

Resultado esperado: **17 pruebas correctas, 0 errores**. La cobertura de líneas del ensamblado `CafeteriaMVC` es **62,1 %** (1.131 de 1.821 líneas), por encima de la meta del 60 %.

Las evidencias quedan versionadas en:

| Archivo | Contenido |
|---|---|
| `docs/calidad/evidencias/dotnet-test.txt` | Salida completa de `dotnet test` |
| `docs/calidad/evidencias/resultados.trx` | Resultados en formato TRX |
| `docs/calidad/evidencias/coverage.cobertura.xml` | Reporte de cobertura (Cobertura) |

---

## Plan de calidad

La carpeta `docs/calidad` reúne el plan de calidad del proyecto:

- `PlanCalidad.tex`: documento fuente (atributos ISO/IEC 25010, casos de uso, diseño y ejecución de casos de prueba, cobertura, registro de defectos, controles por etapa, matriz de trazabilidad y conclusiones).
- `LEEME.md`: instrucciones para compilar el documento y ejecutar las pruebas.
- `imagenes/`: capturas de la aplicación y diagramas de casos de uso (CU-00 a CU-11).
- `evidencias/`: resultados de la suite y cobertura.

Para generar el PDF (requiere una distribución LaTeX con `latexmk`):

```bash
cd docs/calidad
latexmk -pdf -interaction=nonstopmode PlanCalidad.tex
```

---

## Comandos útiles

```bash
# Restaurar herramienta EF local
dotnet tool restore

# Compilar
dotnet build

# Ejecutar
dotnet run

# Ejecutar la suite de pruebas
dotnet test CafeteriaMVC.sln

# Pruebas con reporte de cobertura
dotnet test CafeteriaMVC.sln --collect:"XPlat Code Coverage"

# Aplicar migraciones
dotnet ef database update

# Crear una nueva migración
dotnet ef migrations add NombreDeLaMigracion

# Revertir a una migración anterior
dotnet ef database update NombreDeLaMigracionAnterior

# Eliminar la última migración (si no se aplicó)
dotnet ef migrations remove

# Listar migraciones
dotnet ef migrations list

# Eliminar la base de datos
dotnet ef database drop
```

Desde Visual Studio también están disponibles la **Consola del Administrador de paquetes**:

```powershell
Update-Database
Add-Migration NombreDeLaMigracion
```

---

## Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `No se encontró la cadena de conexión 'DefaultConnection'` | Falta la sección en `appsettings.json`. | Añadir `ConnectionStrings:DefaultConnection`. |
| `Cannot open database "CafeteriaAuroraDb"` | LocalDB no está inicializado. | `sqllocaldb create MSSQLLocalDB` y `sqllocaldb start MSSQLLocalDB`. |
| Error de conexión con SQL Server remoto | Certificado no confiable. | Añadir `TrustServerCertificate=True` o instalar el certificado. |
| `La cuenta está bloqueada temporalmente` | 5 intentos fallidos. | Esperar 15 minutos o reiniciar `AccessFailedCount`/`LockoutEnd` del usuario. |
| El login del admin falla | El usuario se creó con otra contraseña. | Borrar la BD o el usuario y reiniciar para que el *seed* lo recree. |
| Las imágenes no cargan | URL inválida en `ImagenUrl`. | El JS muestra el placeholder; corregir la URL desde el panel. |
| Error al compilar por archivo bloqueado | La app está en ejecución. | Detener la app (`Ctrl+C`) y volver a compilar. |
| Se aplican migraciones en cada arranque | `SeedData` llama a `MigrateAsync()`. | Comportamiento esperado en este proyecto. |
| Las pruebas de integración fallan al conectar | LocalDB no está iniciado. | `sqllocaldb start MSSQLLocalDB` y volver a ejecutar `dotnet test`. |

---

## Alcance y limitaciones

Este proyecto es un **catálogo + panel de administración**. No incluye:

- Carrito de compras, pedidos, pagos o facturación.
- Subida de archivos: las imágenes se referencian por URL.
- Paginación del catálogo (adecuado para el volumen actual).
- Recuperación de contraseña, confirmación de email ni doble factor (Identity está configurado para no exigirlos).
- Gestión de usuarios desde la interfaz (los usuarios se crean por registro o por *seed*).
- Cobertura de pruebas completa: los tests cubren los flujos principales (catálogo, autenticación, CRUD y moneda), pero no todos los casos borde ni la interfaz en navegador.
- API REST / endpoints JSON.
- Registro de auditoría de cambios.

---

## Mejoras futuras

1. Ampliar la cobertura de pruebas a los flujos de cuenta y a los casos borde del CRUD.
2. Implementar paginación y ordenamiento configurable en el catálogo.
3. Subida de imágenes con `IFormFile` y almacenamiento en `wwwroot/uploads`.
4. Mover la cadena de conexión a *User Secrets* y variables de entorno.
5. Añadir recuperación de contraseña y confirmación de correo.
6. Panel de administración de usuarios y roles.
7. Carrito y flujo de pedidos.
8. API REST con documentación OpenAPI/Swagger.
9. *Soft delete* y auditoría (`CreatedAt`, `UpdatedAt`).
10. Dockerfile + `docker-compose` con SQL Server para entorno reproducible.

---

<p align="center">
  <strong>Café Aurora</strong> — grano de origen, tostado artesanal y una buena taza de café. ☕
</p>
