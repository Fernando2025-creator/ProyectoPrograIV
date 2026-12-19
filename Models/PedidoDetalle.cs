namespace CafeteriaMVC.Models
{
    /// <summary>
    /// Linea de un pedido. Guarda una copia del nombre y del precio para que el
    /// historial no cambie si luego se edita el producto.
    /// </summary>
    public class PedidoDetalle
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }

        public Pedido? Pedido { get; set; }

        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
