using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Venta con su lista de detalles. Subtotal, descuento, impuesto y total
    /// son atributos calculados a partir de los detalles y del cliente.
    /// </summary>
    public class Venta
    {
        // Tasa del impuesto de ventas (IVA)
        public const decimal TasaImpuesto = 0.13m;

        private readonly List<DetalleVenta> detalles = new List<DetalleVenta>();

        public int VentaID { get; set; }
        public Cliente Cliente { get; set; }
        public int UsuarioID { get; set; }
        public DateTime FechaVenta { get; set; }

        public IReadOnlyList<DetalleVenta> Detalles
        {
            get { return detalles; }
        }

        public decimal Subtotal
        {
            get { return detalles.Sum(detalle => detalle.SubtotalLinea); }
        }

        public decimal Descuento
        {
            get { return Cliente == null ? 0m : Cliente.CalcularDescuento(Subtotal); }
        }

        public decimal Impuesto
        {
            get { return Math.Round((Subtotal - Descuento) * TasaImpuesto, 2, MidpointRounding.AwayFromZero); }
        }

        public decimal Total
        {
            get { return Subtotal - Descuento + Impuesto; }
        }

        /// <summary>
        /// Agrega un producto a la venta. Si ya estaba, suma la cantidad.
        /// Lanza una excepción con un mensaje claro si los datos no son válidos.
        /// </summary>
        public void AgregarDetalle(Producto producto, int cantidad)
        {
            if (producto == null)
            {
                throw new ArgumentException("Debe seleccionar un producto.");
            }
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
            }

            DetalleVenta existente = detalles.FirstOrDefault(d => d.Producto.ProductoID == producto.ProductoID);
            int cantidadTotal = cantidad + (existente == null ? 0 : existente.Cantidad);

            if (!producto.HayStock(cantidadTotal))
            {
                throw new InvalidOperationException(
                    "No hay existencias suficientes de '" + producto.Nombre +
                    "'. Disponible: " + producto.Stock + ".");
            }

            if (existente == null)
            {
                detalles.Add(new DetalleVenta
                {
                    Producto = producto,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio
                });
            }
            else
            {
                existente.Cantidad = cantidadTotal;
            }
        }

        public bool QuitarDetalle(int productoID)
        {
            DetalleVenta detalle = detalles.FirstOrDefault(d => d.Producto.ProductoID == productoID);
            return detalle != null && detalles.Remove(detalle);
        }

        public void Limpiar()
        {
            detalles.Clear();
        }
    }
}
