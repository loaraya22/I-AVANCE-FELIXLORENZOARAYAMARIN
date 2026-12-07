using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
    /// <summary>
    /// Acceso a datos de la tabla Usuarios (login y consulta de usuarios).
    /// </summary>
    public class UsuarioDatos
    {
        private const string ColumnasSelect =
            "UsuarioID, Cedula, Nombre, Apellidos, Telefono, Correo, NombreUsuario, Clave, Rol, Estado";

        /// <summary>
        /// Devuelve el usuario si el nombre de usuario y la contraseña son correctos
        /// y el usuario está activo; si no, devuelve null.
        /// </summary>
        public Usuario ValidarCredenciales(string nombreUsuario, string clave)
        {
            string sql = "SELECT " + ColumnasSelect + " FROM dbo.Usuarios " +
                         "WHERE NombreUsuario = @NombreUsuario AND Clave = @Clave AND Estado = 1";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@NombreUsuario", (nombreUsuario ?? string.Empty).Trim());
                comando.Parameters.AddWithValue("@Clave", CalcularHash(clave));
                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    return lector.Read() ? MapearUsuario(lector) : null;
                }
            }
        }

        /// <summary>Busca un usuario por su nombre de usuario; devuelve null si no existe.</summary>
        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            string sql = "SELECT " + ColumnasSelect + " FROM dbo.Usuarios WHERE NombreUsuario = @NombreUsuario";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@NombreUsuario", (nombreUsuario ?? string.Empty).Trim());
                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    return lector.Read() ? MapearUsuario(lector) : null;
                }
            }
        }

        /// <summary>
        /// Calcula el hash SHA-256 en hexadecimal mayúscula, con el mismo formato
        /// que usa el script SQL para las contraseñas de prueba.
        /// </summary>
        public static string CalcularHash(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto ?? string.Empty));
                StringBuilder resultado = new StringBuilder(bytes.Length * 2);
                foreach (byte valor in bytes)
                {
                    resultado.Append(valor.ToString("X2"));
                }
                return resultado.ToString();
            }
        }

        private static Usuario MapearUsuario(SqlDataReader lector)
        {
            return new Usuario
            {
                UsuarioID = lector.GetInt32(0),
                Cedula = lector.GetString(1),
                Nombre = lector.GetString(2),
                Apellidos = lector.GetString(3),
                Telefono = lector.GetString(4),
                Correo = lector.GetString(5),
                NombreUsuario = lector.GetString(6),
                Clave = lector.GetString(7),
                Rol = lector.GetString(8),
                Estado = lector.GetBoolean(9)
            };
        }
    }
}
