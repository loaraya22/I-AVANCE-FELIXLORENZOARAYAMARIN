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
            txtCedula.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
