using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;

namespace IAVANCE_FELIXLORENZOARAYAMARIN.Formularios
{
    public partial class FrmInventario : Form
    {
        private int productoSeleccionadoID = 0;

        public FrmInventario()
        {
            InitializeComponent();
        }

        private void FrmInventario_Load(object sender, EventArgs e)
        {
            cboCategoria.Items.AddRange(new object[]
            {
                "Bebidas calientes", "Bebidas frías", "Postres", "Panadería", "Granos"
            });
            CargarProductos();
        }

        private void CargarProductos()
        {
            List<Producto> productos = new ProductoDatos().ObtenerTodos();
            dgvProductos.DataSource = productos;
            MostrarValorTotal(productos);
        }

        private void MostrarValorTotal(List<Producto> productos)
        {
            decimal valorTotal = productos.Where(p => p.Estado).Sum(p => p.ValorInventario);
            lblValorTotal.Text = "Valor del inventario activo: " + valorTotal.ToString("N2");
        }

        private bool ValidarCampos()
        {
            errorProvider.Clear();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                errorProvider.SetError(txtCodigo, "El código es obligatorio.");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider.SetError(txtNombre, "El nombre es obligatorio.");
                esValido = false;
            }
            if (cboCategoria.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategoria, "Seleccione una categoría.");
                esValido = false;
            }
            if (nudPrecio.Value <= 0)
            {
                errorProvider.SetError(nudPrecio, "El precio debe ser mayor que cero.");
                esValido = false;
            }

            return esValido;
        }

        private Producto CrearProductoDesdeCampos()
        {
            Producto producto = new Producto();
            producto.Codigo = txtCodigo.Text.Trim();
            producto.Nombre = txtNombre.Text.Trim();
            producto.Categoria = cboCategoria.SelectedItem.ToString();
            producto.Precio = nudPrecio.Value;
            producto.Stock = (int)nudStock.Value;
            producto.Estado = chkActivo.Checked;
            return producto;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            cboCategoria.SelectedIndex = -1;
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            chkActivo.Checked = true;
            errorProvider.Clear();
            productoSeleccionadoID = 0;
            txtCodigo.Focus();
        }

        private void MostrarErrorBD()
        {
            MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Producto seleccionado = (Producto)dgvProductos.Rows[e.RowIndex].DataBoundItem;

            productoSeleccionadoID = seleccionado.ProductoID;
            txtCodigo.Text = seleccionado.Codigo;
            txtNombre.Text = seleccionado.Nombre;
            cboCategoria.SelectedItem = seleccionado.Categoria;
            nudPrecio.Value = seleccionado.Precio;
            nudStock.Value = seleccionado.Stock;
            chkActivo.Checked = seleccionado.Estado;
            errorProvider.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show("Revise los campos marcados.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                new ProductoDatos().Insertar(CrearProductoDesdeCampos());
                MessageBox.Show("Producto guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProductos();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                errorProvider.SetError(txtCodigo, "Ya existe un producto con este código.");
                MessageBox.Show("Ya existe un producto con ese código.", "Registro duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos())
            {
                MessageBox.Show("Revise los campos marcados.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Producto producto = CrearProductoDesdeCampos();
                producto.ProductoID = productoSeleccionadoID;

                new ProductoDatos().Actualizar(producto);
                MessageBox.Show("Producto modificado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProductos();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                errorProvider.SetError(txtCodigo, "Ya existe otro producto con este código.");
                MessageBox.Show("Ya existe otro producto con ese código.", "Registro duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar el producto " + txtNombre.Text + "?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new ProductoDatos().Eliminar(productoSeleccionadoID);
                MessageBox.Show("Producto eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProductos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "No se puede eliminar: el producto tiene ventas registradas.\n" +
                    "Desmarque \"Activo\" y presione Modificar para desactivarlo.",
                    "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (texto == string.Empty)
            {
                CargarProductos();
                return;
            }

            try
            {
                List<Producto> resultados = new ProductoDatos().Buscar(texto);
                dgvProductos.DataSource = resultados;
                MostrarValorTotal(resultados);

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron productos con ese criterio.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtBuscar.Clear();
            CargarProductos();
        }
    }
}