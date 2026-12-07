using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
    public class ClienteDatos
    {
        private const string ColumnasSelect =
            @"SELECT ClienteID, Cedula, Nombre, Apellidos, Telefono, Correo,
                     PorcentajeDescuento, FechaRegistro
              FROM dbo.Clientes ";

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
            return EjecutarConsulta(ColumnasSelect + "ORDER BY Nombre", null);
        }

        public List<Cliente> Buscar(string texto)
        {
            const string filtro =
                @"WHERE Nombre LIKE @Texto OR Apellidos LIKE @Texto OR Cedula LIKE @Texto
                  ORDER BY Nombre";

            return EjecutarConsulta(ColumnasSelect + filtro, "%" + texto + "%");
        }

        public void Actualizar(Cliente cliente)
        {
            const string consulta =
                @"UPDATE dbo.Clientes
                  SET Cedula = @Cedula, Nombre = @Nombre, Apellidos = @Apellidos,
                      Telefono = @Telefono, Correo = @Correo,
                      PorcentajeDescuento = @Descuento
                  WHERE ClienteID = @ClienteID";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@Cedula", cliente.Cedula);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Correo", cliente.Correo);
                comando.Parameters.AddWithValue("@Descuento", cliente.PorcentajeDescuento);
                comando.Parameters.AddWithValue("@ClienteID", cliente.ClienteID);

                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("El cliente no existe.");
                }
            }
        }

        public void Eliminar(int clienteID)
        {
            const string consulta = "DELETE FROM dbo.Clientes WHERE ClienteID = @ClienteID";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@ClienteID", clienteID);

                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("El cliente no existe.");
                }
            }
        }

        private List<Cliente> EjecutarConsulta(string consulta, string textoBusqueda)
        {
            List<Cliente> clientes = new List<Cliente>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                if (textoBusqueda != null)
                {
                    comando.Parameters.AddWithValue("@Texto", textoBusqueda);
                }

                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        clientes.Add(CrearClienteDesdeLector(lector));
                    }
                }
            }

            return clientes;
        }

        private Cliente CrearClienteDesdeLector(SqlDataReader lector)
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
            return cliente;
        }
    }
}