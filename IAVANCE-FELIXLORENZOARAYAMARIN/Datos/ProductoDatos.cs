using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
    public class ProductoDatos
    {
        private const string ColumnasSelect =
            @"SELECT ProductoID, Codigo, Nombre, Categoria, Precio, Stock, Estado
              FROM dbo.Productos ";

        public void Insertar(Producto producto)
        {
            const string consulta =
                @"INSERT INTO dbo.Productos (Codigo, Nombre, Categoria, Precio, Stock, Estado)
                  VALUES (@Codigo, @Nombre, @Categoria, @Precio, @Stock, @Estado)";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                AgregarParametros(comando, producto);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public List<Producto> ObtenerTodos()
        {
            return EjecutarConsulta(ColumnasSelect + "ORDER BY Categoria, Nombre", null);
        }

        public List<Producto> Buscar(string texto)
        {
            const string filtro =
                @"WHERE Codigo LIKE @Texto OR Nombre LIKE @Texto OR Categoria LIKE @Texto
                  ORDER BY Categoria, Nombre";

            return EjecutarConsulta(ColumnasSelect + filtro, "%" + texto + "%");
        }

        public void Actualizar(Producto producto)
        {
            const string consulta =
                @"UPDATE dbo.Productos
                  SET Codigo = @Codigo, Nombre = @Nombre, Categoria = @Categoria,
                      Precio = @Precio, Stock = @Stock, Estado = @Estado
                  WHERE ProductoID = @ProductoID";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                AgregarParametros(comando, producto);
                comando.Parameters.AddWithValue("@ProductoID", producto.ProductoID);

                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("El producto no existe.");
                }
            }
        }

        public void Eliminar(int productoID)
        {
            const string consulta = "DELETE FROM dbo.Productos WHERE ProductoID = @ProductoID";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@ProductoID", productoID);

                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("El producto no existe.");
                }
            }
        }

        private void AgregarParametros(SqlCommand comando, Producto producto)
        {
            comando.Parameters.AddWithValue("@Codigo", producto.Codigo);
            comando.Parameters.AddWithValue("@Nombre", producto.Nombre);
            comando.Parameters.AddWithValue("@Categoria", producto.Categoria);
            comando.Parameters.AddWithValue("@Precio", producto.Precio);
            comando.Parameters.AddWithValue("@Stock", producto.Stock);
            comando.Parameters.AddWithValue("@Estado", producto.Estado);
        }

        private List<Producto> EjecutarConsulta(string consulta, string textoBusqueda)
        {
            List<Producto> productos = new List<Producto>();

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
                        productos.Add(CrearProductoDesdeLector(lector));
                    }
                }
            }

            return productos;
        }

        private Producto CrearProductoDesdeLector(SqlDataReader lector)
        {
            Producto producto = new Producto();
            producto.ProductoID = (int)lector["ProductoID"];
            producto.Codigo = lector["Codigo"].ToString();
            producto.Nombre = lector["Nombre"].ToString();
            producto.Categoria = lector["Categoria"].ToString();
            producto.Precio = (decimal)lector["Precio"];
            producto.Stock = (int)lector["Stock"];
            producto.Estado = (bool)lector["Estado"];
            return producto;
        }
    }
}
