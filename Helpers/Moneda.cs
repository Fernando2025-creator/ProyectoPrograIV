namespace CafeteriaMVC.Helpers
{
    /// <summary>
    /// Utilidades para mostrar precios en bolivianos (Bs) y desglosar el IVA del 3%.
    /// Los precios almacenados ya incluyen el impuesto.
    /// </summary>
    public static class Moneda
    {
        public const decimal TasaIva = 0.03m;
        public const string Simbolo = "Bs";

        public static string Formatear(decimal monto) => $"{Simbolo} {monto.ToString("N0")}";

        public static string FormatearConCentavos(decimal monto) => $"{Simbolo} {monto.ToString("N2")}";

        /// <summary>Precio sin IVA de un importe que ya incluye el 3%.</summary>
        public static decimal Subtotal(decimal precioConIva) =>
            Math.Round(precioConIva / (1 + TasaIva), 2);

        /// <summary>Monto del IVA (3%) contenido en el precio final.</summary>
        public static decimal Iva(decimal precioConIva) =>
            Math.Round(precioConIva - Subtotal(precioConIva), 2);
    }
}
