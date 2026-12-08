using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
 

    public class UsuarioDatos
    {
        private const string ColumnasSelect =
            "UsuarioID, Cedula, Nombre, Apellidos, Telefono, Correo, NombreUsuario, Clave, Rol, Estado";

     
        public Usuario Autenticar(string nombreUsuario, string claveHash)
        {
            string sql = "SELECT " + ColumnasSelect + " FROM dbo.Usuarios " +
                         "WHERE NombreUsuario = @NombreUsuario AND Clave = @Clave AND Estado = 1";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@NombreUsuario", (nombreUsuario ?? string.Empty).Trim());
                comando.Parameters.AddWithValue("@Clave", claveHash ?? string.Empty);
                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    return lector.Read() ? MapearUsuario(lector) : null;
                }
            }
        }

     
        public List<Usuario> ObtenerActivos()
        {
            string sql = "SELECT " + ColumnasSelect + " FROM dbo.Usuarios " +
                         "WHERE Estado = 1 ORDER BY Nombre, Apellidos";
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        usuarios.Add(MapearUsuario(lector));
                    }
                }
            }
            return usuarios;
        }

        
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
