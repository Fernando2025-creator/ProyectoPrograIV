# Plan de calidad — Cafetería Aurora

Documentación y evidencias del plan de calidad del proyecto formativo.

## Contenido

| Archivo | Descripción |
|---|---|
| `PlanCalidad.tex` | Documento fuente en LaTeX |
| `PlanCalidad.pdf` | Documento compilado (11 → 13 páginas con figuras) |
| `imagenes/` | Capturas de la aplicación incluidas en el documento |
| `evidencias/dotnet-test.txt` | Salida completa de `dotnet test` |
| `evidencias/resultados.trx` | Resultados de prueba en formato TRX |
| `evidencias/coverage.cobertura.xml` | Reporte de cobertura generado por coverlet |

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

Resultado esperado: **17 pruebas correctas, 0 errores** y una cobertura de
líneas cercana al **62 %**.

## Proyecto de pruebas

| Archivo | Contenido |
|---|---|
| `CafeteriaMVC.Tests/CafeteriaWebApplicationFactory.cs` | Fábrica con base LocalDB aislada |
| `CafeteriaMVC.Tests/IntegrationTests.cs` | 12 pruebas de integración |
| `CafeteriaMVC.Tests/MonedaTests.cs` | Pruebas unitarias de moneda y validaciones |

## Imágenes del documento

Las capturas de `imagenes/` se obtuvieron ejecutando la aplicación en
`http://localhost:5080` y navegando con Playwright:

| Imagen | Contenido |
|---|---|
| `catalogo.png` | Catálogo público con los 8 productos |
| `detalle-iva.png` | Detalle de Espresso con subtotal e IVA 3 % |
| `login.png` | Formulario de inicio de sesión |
| `admin-productos.png` | Panel de administración con sesión de Admin |
| `responsive-movil.png` | Catálogo a 390 px, sin desbordamiento |

La gráfica de cobertura de la sección 4 se dibuja directamente con TikZ, por lo
que no depende de archivos externos.
