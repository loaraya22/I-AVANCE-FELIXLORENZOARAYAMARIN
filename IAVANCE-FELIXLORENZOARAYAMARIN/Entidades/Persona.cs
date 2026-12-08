namespace CafeteriaElEspumoso.Entidades
{
 
    public abstract class Persona
    {
     
        private string cedula = string.Empty;
        private string nombre = string.Empty;
        private string apellidos = string.Empty;
        private string telefono = string.Empty;
        private string correo = string.Empty;

     
        public string Cedula
        {
            get { return cedula; }
            set { cedula = LimpiarTexto(value); }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = LimpiarTexto(value); }
        }

        public string Apellidos
        {
            get { return apellidos; }
            set { apellidos = LimpiarTexto(value); }
        }

        public string Telefono
        {
            get { return telefono; }
            set { telefono = LimpiarTexto(value); }
        }

        public string Correo
        {
            get { return correo; }
            set { correo = LimpiarTexto(value); }
        }

        public string NombreCompleto
        {
            get { return (Nombre + " " + Apellidos).Trim(); }
        }


        public virtual string ObtenerResumen()
        {
            return NombreCompleto + " (" + Cedula + ")";
        }

        protected static string LimpiarTexto(string valor)
        {
            return valor == null ? string.Empty : valor.Trim();
        }
    }
}
