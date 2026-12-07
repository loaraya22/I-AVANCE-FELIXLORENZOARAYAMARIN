using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;
using CafeteriaElEspumoso.Utilidades;

namespace IAVANCE_FELIXLORENZOARAYAMARIN.Formularios
{
    public partial class FrmLogin : Form
    {
        private const int MaximoIntentos = 3;
        private int intentosFallidos = 0;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private bool ValidarCampos()
        {
            errorProvider.Clear();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                errorProvider.SetError(txtUsuario, "Ingrese su nombre de usuario.");
                esValido = false;
            }
            if (string.IsNullOrEmpty(txtClave.Text))
            {
                errorProvider.SetError(txtClave, "Ingrese su contraseña.");
                esValido = false;
            }

            return esValido;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                string claveHash = Seguridad.CalcularHash(txtClave.Text);
                Usuario usuario = new UsuarioDatos().Autenticar(txtUsuario.Text.Trim(), claveHash);

                if (usuario == null)
                {
                    RegistrarIntentoFallido();
                    return;
                }

                Sesion.UsuarioActual = usuario;
                DialogResult = DialogResult.OK;
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("La configuración de la conexión no es válida. Revise App.config.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarIntentoFallido()
        {
            intentosFallidos++;
            txtClave.Clear();

            if (intentosFallidos >= MaximoIntentos)
            {
                MessageBox.Show("Superó el número de intentos permitidos. El sistema se cerrará.",
                    "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                DialogResult = DialogResult.Cancel;
                return;
            }

            MessageBox.Show("Usuario o contraseña incorrectos. Intentos restantes: " +
                (MaximoIntentos - intentosFallidos) + ".", "Acceso denegado",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtClave.Focus();
        }
        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }
    }
}
