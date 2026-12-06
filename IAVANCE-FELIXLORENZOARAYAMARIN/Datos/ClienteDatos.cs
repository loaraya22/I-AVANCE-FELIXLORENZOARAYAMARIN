using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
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

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> clientes = new List<Cliente>();

            const string consulta =
                @"SELECT ClienteID, Cedula, Nombre, Apellidos, Telefono, Correo,
                         PorcentajeDescuento, FechaRegistro
                  FROM dbo.Clientes
                  ORDER BY Nombre";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Cliente cliente = new Cliente();
                        cliente.ClienteID = (int)lector["ClienteID"];
                        cliente.Cedula = lector["Cedula"].ToString();
                        cliente.Nombre = lector["Nombre"].ToString();
                        cliente.Apellidos = lector["Apellidos"].ToString();
                        cliente.Telefono = lector["Telefono"].ToString();
                        cliente.Correo = lector["Correo"].ToString();
                        cliente.PorcentajeDescuento = (decimal)lector["PorcentajeDescuento"];
                        cliente.FechaRegistro = (DateTime)lector["FechaRegistro"];
                        clientes.Add(cliente);
                    }
                }
            }

            return clientes;
        }
    }
}