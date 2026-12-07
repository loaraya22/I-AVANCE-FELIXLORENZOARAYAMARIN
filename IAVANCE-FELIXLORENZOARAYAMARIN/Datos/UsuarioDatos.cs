using System.Collections.Generic;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
    public class UsuarioDatos
    {
        public List<Usuario> ObtenerActivos()
        {
            List<Usuario> usuarios = new List<Usuario>();

            const string consulta =
                @"SELECT UsuarioID, Cedula, Nombre, Apellidos, Telefono, Correo,
                         NombreUsuario, Rol, Estado
                  FROM dbo.Usuarios
                  WHERE Estado = 1
                  ORDER BY NombreUsuario";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Usuario usuario = new Usuario();
                        usuario.UsuarioID = (int)lector["UsuarioID"];
                        usuario.Cedula = lector["Cedula"].ToString();
                        usuario.Nombre = lector["Nombre"].ToString();
                        usuario.Apellidos = lector["Apellidos"].ToString();
                        usuario.Telefono = lector["Telefono"].ToString();
                        usuario.Correo = lector["Correo"].ToString();
                        usuario.NombreUsuario = lector["NombreUsuario"].ToString();
                        usuario.Rol = lector["Rol"].ToString();
                        usuario.Estado = (bool)lector["Estado"];
                        usuarios.Add(usuario);
                    }
                }
            }

            return usuarios;
        }
    }
}