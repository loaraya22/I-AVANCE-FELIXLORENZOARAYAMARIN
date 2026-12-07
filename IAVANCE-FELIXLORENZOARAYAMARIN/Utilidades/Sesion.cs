using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Utilidades
{
    /// <summary>Guarda el usuario que inició sesión mientras el programa está abierto.</summary>
    public static class Sesion
    {
        public static Usuario UsuarioActual { get; set; }
    }
}
