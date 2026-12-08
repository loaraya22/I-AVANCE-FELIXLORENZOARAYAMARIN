using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAVANCE_FELIXLORENZOARAYAMARIN.Formularios
{
    public partial class FrmClientes : Form
    {
        private int clienteSeleccionadoID = 0;
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = new ClienteDatos().ObtenerTodos();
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
                new ClienteDatos().Insertar(CrearClienteDesdeCampos());
                MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                errorProvider.SetError(txtCedula, "Ya existe un cliente con esta cédula.");
                MessageBox.Show("Ya existe un cliente con esa cédula.", "Registro duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidarCampos()
        {
            errorProvider.Clear();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                errorProvider.SetError(txtCedula, "La cédula es obligatoria.");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider.SetError(txtNombre, "El nombre es obligatorio.");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                errorProvider.SetError(txtApellidos, "Los apellidos son obligatorios.");
                esValido = false;
            }

            string telefono = txtTelefono.Text.Trim();
            if (telefono.Length != 8 || !telefono.All(char.IsDigit))
            {
                errorProvider.SetError(txtTelefono, "El teléfono debe tener 8 dígitos numéricos.");
                esValido = false;
            }

            string correo = txtCorreo.Text.Trim();
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                errorProvider.SetError(txtCorreo, "Ingrese un correo válido.");
                esValido = false;
            }

            return esValido;
        }

        private Cliente CrearClienteDesdeCampos()
        {
            Cliente cliente = new Cliente();
            cliente.Cedula = txtCedula.Text.Trim();
            cliente.Nombre = txtNombre.Text.Trim();
            cliente.Apellidos = txtApellidos.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Correo = txtCorreo.Text.Trim();
            cliente.PorcentajeDescuento = nudDescuento.Value;
            return cliente;
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            nudDescuento.Value = 0;
            errorProvider.Clear();
            clienteSeleccionadoID = 0;
            txtCedula.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (texto == string.Empty)
            {
                CargarClientes();
                return;
            }

            try
            {
                List<Cliente> resultados = new ClienteDatos().Buscar(texto);
                dgvClientes.DataSource = resultados;

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron clientes con ese criterio.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla.", "Aviso",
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
                Cliente cliente = CrearClienteDesdeCampos();
                cliente.ClienteID = clienteSeleccionadoID;

                new ClienteDatos().Actualizar(cliente);
                MessageBox.Show("Cliente modificado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                errorProvider.SetError(txtCedula, "Ya existe otro cliente con esta cédula.");
                MessageBox.Show("Ya existe otro cliente con esa cédula.", "Registro duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Cliente cliente = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;

            clienteSeleccionadoID = cliente.ClienteID;
            txtCedula.Text = cliente.Cedula;
            txtNombre.Text = cliente.Nombre;
            txtApellidos.Text = cliente.Apellidos;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            nudDescuento.Value = cliente.PorcentajeDescuento;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Está seguro de eliminar este cliente?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                new ClienteDatos().Eliminar(clienteSeleccionadoID);
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar: el cliente tiene ventas asociadas.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
