using System;
using System.Data;
using System.Data.SqlClient;
using CafeteriaElEspumoso.Entidades;

namespace CafeteriaElEspumoso.Datos
{
    public class VentaDatos
    {
        /// <summary>
        /// Guarda la venta, sus detalles y descuenta el stock en una sola transacción:
        /// si algo falla, no se guarda nada.
        /// </summary>
        public void Registrar(Venta venta)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        venta.VentaID = InsertarEncabezado(venta, conexion, transaccion);

                        foreach (DetalleVenta detalle in venta.Detalles)
                        {
                            InsertarDetalle(venta.VentaID, detalle, conexion, transaccion);
                            DescontarStock(detalle, conexion, transaccion);
                        }

                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable ObtenerHistorial()
        {
            const string consulta =
                @"SELECT TOP 50 v.VentaID AS Venta, v.FechaVenta AS Fecha,
                         c.Nombre + ' ' + c.Apellidos AS Cliente,
                         u.NombreUsuario AS Cajero,
                         v.Subtotal, v.Descuento, v.Impuesto, v.Total
                  FROM dbo.Ventas v
                  INNER JOIN dbo.Clientes c ON c.ClienteID = v.ClienteID
                  INNER JOIN dbo.Usuarios u ON u.UsuarioID = v.UsuarioID
                  ORDER BY v.FechaVenta DESC, v.VentaID DESC";

            DataTable tabla = new DataTable();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion))
            {
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        private int InsertarEncabezado(Venta venta, SqlConnection conexion, SqlTransaction transaccion)
        {
            const string consulta =
                @"INSERT INTO dbo.Ventas (ClienteID, UsuarioID, FechaVenta, Subtotal, Descuento, Impuesto, Total)
                  VALUES (@ClienteID, @UsuarioID, @Fecha, @Subtotal, @Descuento, @Impuesto, @Total);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@ClienteID", venta.Cliente.ClienteID);
                comando.Parameters.AddWithValue("@UsuarioID", venta.UsuarioID);
                comando.Parameters.AddWithValue("@Fecha", venta.FechaVenta);
                comando.Parameters.AddWithValue("@Subtotal", venta.Subtotal);
                comando.Parameters.AddWithValue("@Descuento", venta.Descuento);
                comando.Parameters.AddWithValue("@Impuesto", venta.Impuesto);
                comando.Parameters.AddWithValue("@Total", venta.Total);

                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }

        private void InsertarDetalle(int ventaID, DetalleVenta detalle,
                                     SqlConnection conexion, SqlTransaction transaccion)
        {
            const string consulta =
                @"INSERT INTO dbo.DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubtotalLinea)
                  VALUES (@VentaID, @ProductoID, @Cantidad, @Precio, @Subtotal)";

            using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@VentaID", ventaID);
                comando.Parameters.AddWithValue("@ProductoID", detalle.Producto.ProductoID);
                comando.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                comando.Parameters.AddWithValue("@Precio", detalle.PrecioUnitario);
                comando.Parameters.AddWithValue("@Subtotal", detalle.SubtotalLinea);
                comando.ExecuteNonQuery();
            }
        }

        private void DescontarStock(DetalleVenta detalle, SqlConnection conexion, SqlTransaction transaccion)
        {
            // La condición Stock >= @Cantidad evita dejar el inventario en negativo
            const string consulta =
                @"UPDATE dbo.Productos
                  SET Stock = Stock - @Cantidad
                  WHERE ProductoID = @ProductoID AND Stock >= @Cantidad";

            using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                comando.Parameters.AddWithValue("@ProductoID", detalle.Producto.ProductoID);

                if (comando.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException(
                        "Ya no hay existencias suficientes de '" + detalle.Producto.Nombre +
                        "'. Se canceló la venta; revise el inventario.");
                }
            }
        }
    }
}
