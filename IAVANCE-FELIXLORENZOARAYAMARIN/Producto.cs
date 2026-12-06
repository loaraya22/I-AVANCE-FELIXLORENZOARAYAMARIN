namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Producto del menú / inventario de la cafetería.
    /// </summary>
    public class Producto
    {
        public int ProductoID { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Estado { get; set; }

        /// <summary>Indica si hay unidades suficientes para vender.</summary>
        public bool HayStock(int cantidad)
        {
            return Estado && cantidad > 0 && Stock >= cantidad;
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
