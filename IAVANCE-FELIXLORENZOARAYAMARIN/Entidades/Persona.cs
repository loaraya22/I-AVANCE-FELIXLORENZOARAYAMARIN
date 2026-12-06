namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Clase base abstracta con los datos comunes de una persona.
    /// De ella heredan Cliente y Usuario (herencia).
    /// </summary>
    public abstract class Persona
    {
        // Atributos privados (encapsulamiento)
        private string cedula = string.Empty;
        private string nombre = string.Empty;
        private string apellidos = string.Empty;
        private string telefono = string.Empty;
        private string correo = string.Empty;

        // Propiedades públicas con get y set; el set limpia espacios sobrantes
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

        // Atributo calculado
        public string NombreCompleto
        {
            get { return (Nombre + " " + Apellidos).Trim(); }
        }

        // Método virtual: las clases hijas pueden sobrescribirlo (polimorfismo)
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
