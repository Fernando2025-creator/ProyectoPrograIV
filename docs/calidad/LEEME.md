# Plan de calidad — Cafetería Aurora

Documentación y evidencias del plan de calidad del proyecto formativo.

## Contenido

| Archivo | Descripción |
|---|---|
| `PlanCalidad.tex` | Documento fuente en LaTeX |
| `PlanCalidad.pdf` | Documento compilado (11 → 13 páginas con figuras) |
| `imagenes/` | Capturas de la aplicación incluidas en el documento |
| `evidencias/dotnet-test.txt` | Salida de `dotnet test` (ejecución base) |
| `evidencias/dotnet-test-sqlserver.txt` | Salida de `dotnet test -c Release` contra SQL Server (25/25) |
| `evidencias/test-results.html` | Reporte HTML de resultados de prueba |
| `evidencias/resultados.trx` | Resultados de prueba en formato TRX |
| `evidencias/coverage.cobertura.xml` | Reporte de cobertura generado por coverlet (70,4 % líneas / 55,5 % ramas) |
| `evidencias/07-carrito.png` | Captura del carrito (generada en esta sesión) |
| `evidencias/08-checkout.png` | Captura del checkout simulado (generada en esta sesión) |
| `evidencias/09-confirmacion.png` | Captura de la confirmación animada (generada en esta sesión) |

## Compilar el PDF

Desde esta carpeta:

```powershell
latexmk -pdf -interaction=nonstopmode PlanCalidad.tex
```

O bien, sin `latexmk`:

```powershell
pdflatex PlanCalidad.tex
pdflatex PlanCalidad.tex
```

También puede subirse `PlanCalidad.tex` a Overleaf y compilarlo allí.

## Ejecutar las pruebas

Desde la raíz del repositorio:

```powershell
dotnet test CafeteriaMVC.sln --collect:"XPlat Code Coverage"
```

Resultado esperado: **25 pruebas correctas, 0 errores** y una cobertura de
líneas cercana al **70,4 %** (ramas 55,5 %).

## Proyecto de pruebas

| Archivo | Contenido |
|---|---|
| `CafeteriaMVC.Tests/CafeteriaWebApplicationFactory.cs` | Fábrica con base LocalDB aislada |
| `CafeteriaMVC.Tests/IntegrationTests.cs` | 20 pruebas de integración (catálogo, auth, registro, carrito y checkout) |
| `CafeteriaMVC.Tests/MonedaTests.cs` | 5 pruebas unitarias (3 casos de moneda + formato + validación de producto) |

## Imágenes del documento

Las capturas de `imagenes/` y `evidencias/` se obtuvieron ejecutando la aplicación en
`http://localhost:5108` y navegando con Playwright (Microsoft Edge):

| Imagen | Contenido |
|---|---|
| `catalogo.png` / `01-home-catalogo.png` | Catálogo público con los 8 productos |
| `detalle-iva.png` / `03-detalle-producto.png` | Detalle de producto con subtotal e IVA 3 % |
| `login.png` / `02-login.png` | Formulario de inicio de sesión |
| `admin-productos.png` | Panel de administración con sesión de Admin |
| `responsive-movil.png` / `04-home-movil.png` | Catálogo a 390 px, sin desbordamiento |
| `07-carrito.png` | Carrito con productos, cantidades y resumen |
| `08-checkout.png` | Checkout simulado con datos del cliente |
| `09-confirmacion.png` | Confirmación animada del pedido y botón de imprimir recibo |

La gráfica de cobertura de la sección 4 se dibuja directamente con TikZ, por lo
que no depende de archivos externos.
