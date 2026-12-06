namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Usuario que ingresa al sistema. Hereda los datos personales de Persona.
    /// </summary>
    public class Usuario : Persona
    {
        public const string RolAdministrador = "Administrador";
        public const string RolCajero = "Cajero";

        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }

        // Hash SHA-256 de la contraseña (nunca se guarda el texto original)
        public string Clave { get; set; }

        public string Rol { get; set; }
        public bool Estado { get; set; }

        // Atributo calculado
        public bool EsAdministrador
        {
            get { return Rol == RolAdministrador; }
        }

        public override string ObtenerResumen()
        {
            return base.ObtenerResumen() + " - Rol: " + Rol;
        }
    }
}
