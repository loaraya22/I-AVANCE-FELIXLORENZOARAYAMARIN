using System;

namespace CafeteriaElEspumoso.Entidades
{

    public class DetalleVenta
    {
        public int DetalleID { get; set; }
        public int VentaID { get; set; }
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        
        public decimal PrecioUnitario { get; set; }

        public decimal SubtotalLinea
        {
            get { return Math.Round(PrecioUnitario * Cantidad, 2, MidpointRounding.AwayFromZero); }
        }
    }
}
