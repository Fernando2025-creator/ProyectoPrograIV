using System.ComponentModel.DataAnnotations;
using CafeteriaMVC.Helpers;
using CafeteriaMVC.Models;

namespace CafeteriaMVC.Tests;

public class MonedaTests
{
    [Theory]
    [InlineData(15, 14.56, 0.44)]
    [InlineData(100, 97.09, 2.91)]
    [InlineData(12, 11.65, 0.35)]
    public void CalculaSubtotalEIvaDelTresPorCiento(decimal precioConIva, decimal subtotalEsperado, decimal ivaEsperado)
    {
        Assert.Equal(subtotalEsperado, Moneda.Subtotal(precioConIva));
        Assert.Equal(ivaEsperado, Moneda.Iva(precioConIva));
    }

    [Fact]
    public void FormateaElPrecioEnBolivianos()
    {
        Assert.Equal("Bs 15", Moneda.Formatear(15));
        Assert.Equal("Bs 28", Moneda.Formatear(28));
    }

    [Fact]
    public void ProductoVacio_GeneraErroresDeValidacionEnEspanol()
    {
        var producto = new Producto();
        var resultados = new List<ValidationResult>();

        var esValido = Validator.TryValidateObject(
            producto,
            new ValidationContext(producto),
            resultados,
            validateAllProperties: true);

        Assert.False(esValido);
        Assert.Contains(resultados, r => r.ErrorMessage == "El nombre del producto es obligatorio.");
        Assert.Contains(resultados, r => r.ErrorMessage == "La descripción es obligatoria.");
        Assert.Contains(resultados, r => r.ErrorMessage == "El precio debe estar entre Bs 1 y Bs 9.999.");
        Assert.Contains(resultados, r => r.ErrorMessage == "Selecciona una categoría válida.");
    }
}
