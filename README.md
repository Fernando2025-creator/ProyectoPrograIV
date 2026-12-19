# Cafe Aurora - Cafeteria Artesanal (ASP.NET Core MVC)

Aplicacion web desarrollada con **ASP.NET Core 8 MVC**, **Entity Framework Core 8**, **ASP.NET Core Identity** y **SQL Server** para la gestion y exhibicion del catalogo de una cafeteria artesanal.

El sistema resuelve dos necesidades:

1. **Catalogo publico** para clientes: explorar la carta, filtrar por categoria, buscar por nombre/descripcion y ver el detalle de cada bebida con su desglose de IVA.
2. **Panel de administracion** protegido por roles: CRUD completo de categorias y productos, control de disponibilidad e imagenes.

> Proyecto academico - Programacion IV.

## Caracteristicas

### Catalogo publico
- Pagina de inicio con hero, franja de beneficios y catalogo.
- Filtro por categoria y busqueda por nombre/descripcion (`GET`, combinables).
- Ordenamiento: disponibles primero, luego por nombre.
- Tarjetas con imagen, categoria, descripcion, precio y estado **Agotado**.
- Detalle con migas de pan, precio, **desglose de IVA (3%)** y hasta 3 productos relacionados.
- Estado vacio cuando no hay resultados.
- Fallback de imagen a `placeholder.svg` cuando una URL falla.

### Autenticacion y autorizacion
- Registro e inicio de sesion con ASP.NET Core Identity.
- Roles: **Admin** y **Cliente** (el registro publico crea clientes).
- Contrasenas con hash, bloqueo por intentos fallidos y proteccion CSRF en todos los `POST`.
- Redireccion segura post-login (solo URLs locales).
- Mensajes de error de Identity traducidos al espanol.
- El registro exige marcar la casilla de terminos y condiciones (validacion corregida).

### Panel de administracion (Admin)
- **Categorias**: listar, ver, crear, editar y eliminar. Nombre unico (app + indice unico en BD). No se elimina una categoria con productos asociados.
- **Productos**: listar, ver, crear, editar y eliminar. Validacion de categoria, imagen por defecto si la URL queda vacia.

### Carrito y checkout simulado
- Stock visible en catalogo y detalle; solo los productos disponibles y con stock muestran el boton **Agregar al carrito**.
- Badge del carrito en la barra de navegacion con animacion pop al cambiar la cantidad.
- Al agregar un producto se muestra un toast de confirmacion y una animacion de vuelo del producto hacia el icono del carrito (sin emojis, con Bootstrap Icons).
- Pagina de carrito con resumen, cantidades y eliminacion de items.
- Checkout 100% simulado (no cobra): registra el pedido, crea los detalles y descuenta el stock de productos dentro de una transaccion en SQL Server.
- Confirmacion con tarjeta animada y numero de pedido.
- El carrito se guarda en sesion; la base de datos es la fuente de verdad para precio y stock.
- Nuevas tablas: `Pedidos` y `PedidoDetalles` (con restricciones, indices e historial de migracion EF `20261218200225_AgregarInventarioYPedidos`).

## Stack tecnologico

| Componente | Detalle |
|---|---|
| Framework | ASP.NET Core MVC (`net8.0`) |
| ORM | Entity Framework Core 8.0.34 |
| Base de datos | SQL Server (probado en SQL Server 2022) |
| Autenticacion | ASP.NET Core Identity 8.0.34 |
| Frontend | Bootstrap 5, Bootstrap Icons (CDN), jQuery, jQuery Validation |
| Pruebas | xUnit 2.5.3, `Microsoft.AspNetCore.Mvc.Testing` 8.0.34, coverlet |
| Cultura | `es-BO` (moneda Bs, IVA 3%) |

## Requisitos previos

- .NET SDK 8.0+ (el proyecto compila tambien con SDK 11 mediante roll-forward).
- SQL Server con autenticacion de Windows (o ajustar la cadena de conexion).
- `dotnet-ef` (herramienta local, ver `.config/dotnet-tools.json`).

## Puesta en marcha

```bash
# 1. Clonar
git clone https://github.com/Fernando2025-creator/ProyectoPrograIV.git
cd ProyectoPrograIV

# 2. Restaurar dependencias y herramienta EF
dotnet restore
dotnet tool restore

# 3. Crear la base de datos (opcion A: script SQL)
#    Abrir script.sql en SSMS y ejecutarlo, o por consola:
sqlcmd -S DESKTOP-ADFU8J4 -E -i script.sql

#    (opcion B: migraciones EF, requiere runtime .NET 8 o roll-forward)
#    $env:DOTNET_ROLL_FORWARD='Major'; dotnet ef database update

# 4. Ajustar la cadena de conexion en appsettings.json si tu servidor no es DESKTOP-ADFU8J4

# 5. Ejecutar
dotnet run
```

La aplicacion queda disponible (por defecto) en `http://localhost:5108`.

> Nota: al arrancar la app, `SeedData` aplica migraciones pendientes y siembra roles, usuario admin y catalogo inicial (idempotente). Si ya ejecutaste `script.sql`, la migracion se detecta como aplicada y solo se completa el seed si faltan datos.

## Credenciales de acceso (documentacion interna)

| Campo | Valor |
|---|---|
| Correo | `admin@cafeteria.com` |
| Contrasena | `Admin123*` |
| Rol | `Admin` |

Estas credenciales se documentan aqui para el equipo de pruebas, pero **ya no se muestran en la pantalla de inicio de sesion**: se conservan unicamente en la base de datos (`SeedData`) para mantener una experiencia realista. Los usuarios registrados desde la interfaz se crean con rol **Cliente**.

## Base de datos (SQL Server)

- **Servidor:** `DESKTOP-ADFU8J4` (autenticacion de Windows).
- **Base de datos:** `CafeteriaAuroraDb`.
- **Script completo:** [`script.sql`](script.sql) (crea la BD y el esquema completo, idempotente).
- **Cadena de conexion (appsettings.json):**
  `Server=DESKTOP-ADFU8J4;Database=CafeteriaAuroraDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

### Modelo de datos
- `Categorias` (1) — (N) `Productos`, borrado restringido (`ON DELETE NO ACTION`) y `Nombre` de categoria unico.
- `Productos` incluye `Stock` (entero, no negativo) y precios `decimal(10,2)` con IVA incluido (3%).
- `Pedidos` (1) — (N) `PedidoDetalles`, con instantanea de precio/nombre y descuento transaccional de stock en el checkout simulado.
- Tablas ASP.NET Identity (`AspNetUsers`, `AspNetRoles`, etc.) con `ApplicationUser.NombreCompleto`.

## Estructura del proyecto

```
ProyectoPrograIV/
├── Controllers/        # Account, Home, Categorias, Productos
├── Data/               # ApplicationDbContext, SeedData
├── Helpers/            # Moneda (Bs, subtotal, IVA 3%) y DebeAceptarAttribute
├── Migrations/         # Migracion InitialCreate
├── Models/             # ApplicationUser, Categoria, Producto, ErrorViewModel
├── ViewModels/         # CatalogoViewModel, LoginViewModel, RegistroViewModel
├── Views/              # Razor views (Account, Categorias, Home, Productos, Shared)
├── wwwroot/            # css, js, imagenes SVG, librerias (Bootstrap, icons, jQuery)
├── CafeteriaMVC.Tests/ # Pruebas unitarias e integracion (xUnit)
├── docs/calidad/       # Evidencias y material de calidad
├── script.sql          # Script SQL Server listo para ejecutar
├── appsettings.json
├── Program.cs
└── README.md
```

## Arquitectura

Patron **MVC** en una sola capa de aplicacion:

- **Modelo:** entidades EF Core + ViewModels para formularios/catalogo.
- **Vista:** Razor views con layout compartido, partials y Bootstrap/Bootstrap Icons.
- **Controlador:** logica de flujo, validacion y acceso a datos via `ApplicationDbContext`.

Decisiones clave:
- `[Authorize(Roles = "Admin")]` en controladores de administracion.
- `[Bind]` explicito en POST para evitar over-posting.
- `AsNoTracking()` en consultas de lectura.
- Validacion doble de nombre de categoria (aplicacion + indice unico en BD).
- `RedirectToLocal` para evitar open redirect.
- Mensajes flash via `TempData`; fallback de imagenes en `wwwroot/js/site.js`.

## Pruebas automatizadas

La solucion incluye `CafeteriaMVC.Tests` (xUnit) con 25 pruebas (20 de integracion y 5 unitarias):

- **Unitarias:** calculo/formatos de moneda (`Moneda`, 3 casos de la teoria) y validaciones del modelo `Producto`.
- **Integracion** (`WebApplicationFactory<Program>`): catalogo y busqueda/filtro, detalle con IVA, 404, redireccion a login, acceso admin, bloqueo a cliente, alta valida de producto, validaciones de formulario, rechazo de categoria duplicada, bloqueo de borrado de categoria con productos, registro con/sin terminos aceptados, ausencia de validacion `Range` incompatible en la casilla, no exposicion de credenciales demo en el login, agregado al carrito (JSON/resumen), checkout con descuento de stock y vaciado de carrito, rechazo de producto sin stock y redireccion al carrito cuando no hay carrito.

Ejecucion:

```bash
dotnet test CafeteriaMVC.sln -c Release
```

Resultado de la ultima ejecucion (2026-12-18, contra SQL Server `DESKTOP-ADFU8J4`):

- **Total: 25 | Superadas: 25 | Fallidas: 0 | Omitidas: 0 | Duracion: ~4 s**
- Cobertura (coverlet): **70,4 % lineas (1816/2578) y 55,5 % ramas (430/775)**.
- Evidencia (texto): `docs/calidad/evidencias/dotnet-test-sqlserver.txt`
- Evidencia (HTML): `docs/calidad/evidencias/test-results.html`
- Evidencia (captura): `docs/calidad/evidencias/05-tests-resultado.png`

![Resultado de pruebas](docs/calidad/evidencias/05-tests-resultado.png)

## Capturas

| Catalogo (desktop) | Detalle de producto |
|---|---|
| ![Catalogo](docs/calidad/evidencias/01-home-catalogo.png) | ![Detalle](docs/calidad/evidencias/03-detalle-producto.png) |

| Login (sin cuenta demo) | Catalogo (movil) |
|---|---|
| ![Login](docs/calidad/evidencias/02-login.png) | ![Movil](docs/calidad/evidencias/04-home-movil.png) |

| Carrito | Confirmacion de pedido |
|---|---|
| ![Carrito](docs/calidad/evidencias/07-carrito.png) | ![Confirmacion](docs/calidad/evidencias/09-confirmacion.png) |

![Registro con casilla de terminos](docs/calidad/evidencias/06-registro-terminos.png)
![Checkout simulado](docs/calidad/evidencias/08-checkout.png)

## Notas de seguridad

- No se suben secretos: la conexion usa autenticacion de Windows integrada.
- Cookies de autenticacion `HttpOnly`, expiracion 8h con sliding expiration.
- Antiforgery token en formularios POST.
- Registro con politicas de contrasena fuertes, lockout y aceptacion explicita de terminos.
- Las credenciales de administrador no se renderizan en la interfaz de login.

## Documentacion adicional

- `docs/calidad/PlanCalidad.tex` - plan/informe de calidad (LaTeX).
- `docs/calidad/LEEME.md` - notas del material de calidad.
- `docs/informe.tex` - informe tecnico en formato APA 7.


