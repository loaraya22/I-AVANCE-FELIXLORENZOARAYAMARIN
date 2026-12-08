namespace CafeteriaElEspumoso.Entidades
{

    public class Usuario : Persona
    {
        public const string RolAdministrador = "Administrador";
        public const string RolCajero = "Cajero";

        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }

        public string Clave { get; set; }

        public string Rol { get; set; }
        public bool Estado { get; set; }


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
