using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using CafeteriaElEspumoso.Datos;
using CafeteriaElEspumoso.Entidades;

namespace IAVANCE_FELIXLORENZOARAYAMARIN.Formularios
{
    public partial class FrmVentas : Form
    {
        private Venta ventaActual = new Venta();

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            try
            {
                CargarClientes();
                CargarCajeros();
                CargarProductos();
                CargarHistorial();
                MostrarDetalles();
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
        }

        private void CargarClientes()
        {
            List<Cliente> clientes = new ClienteDatos().ObtenerTodos();
            cboCliente.DataSource = clientes;

            Cliente general = clientes.FirstOrDefault(c => c.Cedula == "0-0000-0000");
            if (general != null)
            {
                cboCliente.SelectedItem = general;
            }
        }

        private void CargarCajeros()
        {
            cboCajero.DisplayMember = "NombreUsuario";
            cboCajero.DataSource = new UsuarioDatos().ObtenerActivos();
        }

        private void CargarProductos()
        {
            // Solo se pueden vender productos activos y con existencias
            cboProducto.DataSource = new ProductoDatos().ObtenerTodos()
                .Where(p => p.HayStock(1)).ToList();
        }

        private void CargarHistorial()
        {
            dgvHistorial.DataSource = new VentaDatos().ObtenerHistorial();
        }

        private void MostrarDetalles()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = ventaActual.Detalles.ToList();
            OcultarColumna("DetalleID");
            OcultarColumna("VentaID");
            MostrarTotales();
        }

        private void OcultarColumna(string nombre)
        {
            if (dgvDetalle.Columns[nombre] != null)
            {
                dgvDetalle.Columns[nombre].Visible = false;
            }
        }

        private void MostrarTotales()
        {
            lblSubtotal.Text = "Subtotal: " + ventaActual.Subtotal.ToString("N2");
            lblDescuento.Text = "Descuento: " + ventaActual.Descuento.ToString("N2");
            lblImpuesto.Text = "IVA (13 %): " + ventaActual.Impuesto.ToString("N2");
            lblTotal.Text = "Total: " + ventaActual.Total.ToString("N2");
        }

        private void MostrarErrorBD()
        {
            MessageBox.Show("Ocurrió un error con la base de datos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void NuevaVenta()
        {
            ventaActual = new Venta();
            ventaActual.Cliente = cboCliente.SelectedItem as Cliente;
            nudCantidad.Value = 1;
            errorProvider.Clear();
            CargarProductos();
            CargarHistorial();
            MostrarDetalles();
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // El descuento depende del cliente, por eso se recalculan los totales
            ventaActual.Cliente = cboCliente.SelectedItem as Cliente;
            MostrarTotales();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            Producto producto = cboProducto.SelectedItem as Producto;
            if (producto == null)
            {
                errorProvider.SetError(cboProducto, "Seleccione un producto.");
                return;
            }

            try
            {
                ventaActual.AgregarDetalle(producto, (int)nudCantidad.Value);
                nudCantidad.Value = 1;
                MostrarDetalles();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Existencias insuficientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una línea de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DetalleVenta detalle = (DetalleVenta)dgvDetalle.CurrentRow.DataBoundItem;
            ventaActual.QuitarDetalle(detalle.Producto.ProductoID);
            MostrarDetalles();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            if (cboCliente.SelectedItem == null)
            {
                errorProvider.SetError(cboCliente, "Seleccione un cliente.");
                return;
            }

            Usuario cajero = cboCajero.SelectedItem as Usuario;
            if (cajero == null)
            {
                errorProvider.SetError(cboCajero, "Seleccione un cajero.");
                return;
            }

            if (ventaActual.Detalles.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto a la venta.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "Total a cobrar: " + ventaActual.Total.ToString("N2") + "\n¿Registrar la venta?",
                "Confirmar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ventaActual.UsuarioID = cajero.UsuarioID;
                ventaActual.FechaVenta = DateTime.Now;

                new VentaDatos().Registrar(ventaActual);

                MessageBox.Show("Venta registrada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                NuevaVenta();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CargarProductos();
            }
            catch (SqlException)
            {
                MostrarErrorBD();
            }
        }

        private void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            if (ventaActual.Detalles.Count > 0)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Se descartarán los productos de la venta actual. ¿Continuar?",
                    "Nueva venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                {
                    return;
                }
            }

            NuevaVenta();
        }
    }
}

