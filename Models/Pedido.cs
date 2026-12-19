namespace CafeteriaMVC.Models
{
    /// <summary>
    /// Pedido de demostración: se registra en la base de datos y descuenta inventario,
    /// pero no procesa ningún pago real.
    /// </summary>
    public class Pedido
    {
        public int Id { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public string ClienteNombre { get; set; } = string.Empty;

        public string ClienteEmail { get; set; } = string.Empty;

        public string? ClienteTelefono { get; set; }

        public string? Notas { get; set; }

        public string MetodoPago { get; set; } = "Pago al retiro (simulado)";

        public decimal Total { get; set; }

        public string? UsuarioId { get; set; }

        public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();
    }
}
