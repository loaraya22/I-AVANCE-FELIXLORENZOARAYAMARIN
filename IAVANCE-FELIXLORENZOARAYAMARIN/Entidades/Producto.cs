namespace CafeteriaElEspumoso.Entidades
{

    public class Producto
    {
        public int ProductoID { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Estado { get; set; }

 
        public bool HayStock(int cantidad)
        {
            return Estado && cantidad > 0 && Stock >= cantidad;
        }

        public decimal ValorInventario
        {
            get { return Precio * Stock; }
        }

        public string EstadoStock
        {
            get
            {
                if (!Estado) return "Inactivo";
                if (Stock == 0) return "Agotado";
                if (Stock <= 10) return "Stock bajo";
                return "Disponible";
            }
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
