using System;

namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Una línea de la venta: un producto con su cantidad.
    /// </summary>
    public class DetalleVenta
    {
        public int DetalleID { get; set; }
        public int VentaID { get; set; }
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        // Se guarda el precio del momento de la venta, aunque luego cambie el producto
        public decimal PrecioUnitario { get; set; }

        // Atributo calculado
        public decimal SubtotalLinea
        {
            get { return Math.Round(PrecioUnitario * Cantidad, 2, MidpointRounding.AwayFromZero); }
        }
    }
}
