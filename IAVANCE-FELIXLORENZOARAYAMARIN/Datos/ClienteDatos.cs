using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IAVANCE_FELIXLORENZOARAYAMARIN.Datos
{
    public class ClienteDatos
    {
        public void Insertar(Cliente cliente)
        {
            const string consulta =
                @"INSERT INTO dbo.Clientes
                  (Cedula, Nombre, Apellidos, Telefono, Correo, PorcentajeDescuento)
                  VALUES (@Cedula, @Nombre, @Apellidos, @Telefono, @Correo, @Descuento)";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@Cedula", cliente.Cedula);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Correo", cliente.Correo);
                comando.Parameters.AddWithValue("@Descuento", cliente.PorcentajeDescuento);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}