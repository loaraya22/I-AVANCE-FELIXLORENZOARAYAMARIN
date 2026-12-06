using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;

namespace CafeteriaElEspumoso.Datos
{
    /// <summary>
    /// Centraliza la conexión con SQL Server. La cadena de conexión se lee de App.config.
    /// </summary>
    public static class ConexionBD
    {
        private const string NombreCadenaConexion = "CafeteriaDB";

        /// <summary>Crea una conexión nueva (sin abrir). Quien la use debe cerrarla con using.</summary>
        public static SqlConnection ObtenerConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings[NombreCadenaConexion];

            if (configuracion == null)
            {
                throw new InvalidOperationException(
                    "No se encontró la cadena de conexión '" + NombreCadenaConexion + "' en App.config.");
            }

            return new SqlConnection(configuracion.ConnectionString);
        }

        /// <summary>
        /// Intenta abrir la conexión. Devuelve un mensaje comprensible para el usuario;
        /// el detalle técnico solo se escribe en la ventana de depuración.
        /// </summary>
        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                }
                mensaje = "Conexión exitosa con la base de datos.";
                return true;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                mensaje = "No se pudo conectar con la base de datos. " +
                          "Verifique que SQL Server esté en ejecución y que la cadena de conexión sea correcta.";
                return false;
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine(ex.Message);
                mensaje = "La configuración de la conexión no es válida. Revise el archivo App.config.";
                return false;
            }
        }
    }
}
