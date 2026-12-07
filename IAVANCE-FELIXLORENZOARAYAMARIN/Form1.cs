using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;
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

        }


        private void button1_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            cliente.Cedula = "3-1111-2222";
            cliente.Nombre = "Prueba";
            cliente.Apellidos = "Uno";
            cliente.Telefono = "88880000";
            cliente.Correo = "prueba@correo.com";
            cliente.PorcentajeDescuento = 5;

            new ClienteDatos().Insertar(cliente);
            MessageBox.Show("Cliente guardado.");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblclientes_Click(object sender, EventArgs e)
        {
            FrmClientes formulario = new FrmClientes();
            formulario.ShowDialog();
        }

        private void lblInventarios_Click(object sender, EventArgs e)
        {
            FrmInventario formulario = new FrmInventario();
            formulario.ShowDialog();
        }

        private void lblVentas_Click(object sender, EventArgs e)
        {
            FrmVentas formulario = new FrmVentas();
            formulario.ShowDialog();
        }
    }
}
