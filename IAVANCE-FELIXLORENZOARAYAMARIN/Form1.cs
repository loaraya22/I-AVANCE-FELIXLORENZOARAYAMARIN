using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;
using CafeteriaElEspumoso.Utilidades;
using IAVANCE_FELIXLORENZOARAYAMARIN.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAVANCE_FELIXLORENZOARAYAMARIN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarMenu();
        }

        // Conecta los eventos y deja los labels con aspecto de botón
        private void ConfigurarMenu()
        {
            Label[] opciones = { lblclientes, lblInventarios, lblVentas, lblgeneral, lblseguridad };
            foreach (Label opcion in opciones)
            {
                opcion.Cursor = Cursors.Hand;
            }

            Load += Form1_Load;
            lblclientes.Click += lblclientes_Click;
            lblInventarios.Click += lblinventarios_Click;
            lblVentas.Click += lblventas_Click;
            lblgeneral.Click += lblgeneral_Click;
            lblseguridad.Click += lblseguridad_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Usuario usuario = Sesion.UsuarioActual;
            Text = "Cafetería El Espumoso - " + usuario.NombreCompleto + " (" + usuario.Rol + ")";

            // Control de acceso por rol: solo el administrador entra a Seguridad
            lblseguridad.Enabled = usuario.EsAdministrador;
        }

        private void lblclientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmClientes());
        }

        private void lblinventarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmInventario());
        }

        private void lblventas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVentas());
        }

        private void lblgeneral_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de la Cafetería El Espumoso\nProyecto final ISB-13 Programación II",
                "Acerca del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblseguridad_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea cerrar la sesión?",
                "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // Abre un módulo y espera a que se cierre para volver al menú
        private void AbrirFormulario(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }
    }
}