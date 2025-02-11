using Microsoft.Office.Interop.Excel;
using SistemaPos.Entidades;
using SistemaPos.Negocio;
using SistemaPos.Repositorios;
using SistemasPos.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaPOS
{
    public partial class FrmFacturacionVentas : Form
    {
        private FacturacionVentas objFacturacliente;
        private NegFacturacionVentas objNegFacturacionVentas;
        private NegProducto objNegocioProductos;
        private List<DetalleVentas> listaDetalleVenta = new List<DetalleVentas>();
        private Producto objProducto;
        private NegFormasPago objNegocioFormasPago;
        private Usuario objUsuario;
        private RepositorioProducto objrepositorioProducto;
        private DetalleVentas objDetalleVentas;
        private NegCliente objNegCliente;

        public FrmFacturacionVentas()
        {
            InitializeComponent();
            objFacturacliente = new FacturacionVentas();
            objNegFacturacionVentas = new NegFacturacionVentas();
            objNegocioProductos = new NegProducto();
            objProducto = new Producto();
            objNegocioFormasPago = new NegFormasPago();
            listaDetalleVenta = new List<DetalleVentas>();
            objUsuario = new Usuario();
            objrepositorioProducto = new RepositorioProducto();
            objDetalleVentas = new DetalleVentas();
            objNegCliente = new NegCliente();
            CargarCombos();
            CargarCliente();

        }
        private void CargarCliente()
        {
            string cliente = "Generico";
            Cliente objCliente = objNegCliente.validar(cliente);
            txtCliente.Text = objCliente.NombreCliente;
            objFacturacliente.Cliente = objCliente;


        }
        private void CargarCombos()
        {

            List<FormasPago> listaFormasPago = objNegocioFormasPago.Consultar(false);
            cbFormasPago.ValueMember = "IdformaPago";
            cbFormasPago.DisplayMember = "NombreMetodoPago";
            cbFormasPago.DataSource = listaFormasPago;
            cbFormasPago.SelectedIndex = 1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FrmCliente frmCliente = new FrmCliente();
            frmCliente.ShowDialog();

            objFacturacliente.Cliente = frmCliente.ClienteFactura;

            if (objFacturacliente.Cliente != null)
                txtCliente.Text = objFacturacliente.Cliente.NombreCliente;
            else
            {
                CargarCliente();
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FormasPago objFormasPago = new FormasPago();
            Usuario objUsuario = new Usuario();

            objFacturacliente.DetalleVentas = listaDetalleVenta;
            objFormasPago.IdFormaPago = Convert.ToInt32(cbFormasPago.SelectedValue);
            objFacturacliente.FormasDePago = objFormasPago;
            objFacturacliente.ValorDescuento = 0;
            objFacturacliente.ValorCambio = Convert.ToInt32(Lblcambio.Text);
            objFacturacliente.ValorVenta = Convert.ToInt32(LblTotalPago.Text);
            objUsuario.IdUsuario = SesionUsuario.usuarioActual.IdUsuario;
            objFacturacliente.Usuario = objUsuario;
            string mensaje = objNegFacturacionVentas.Guardar(objFacturacliente);


            foreach (var detalle in listaDetalleVenta)
            {
                objrepositorioProducto.modificarCantidad(detalle);
            }

            cbFormasPago.SelectedIndex = 1;
            LblTotalPago.Text = "0";
            Lblcambio.Text = "0";
            txtEfectivo.Text = "";
            txtCodigoBarras.Focus();
            MessageBox.Show(mensaje + " SISTEMA POS");
            dgvDetalleVentas.DataSource = null;
            listaDetalleVenta.Clear();

        }
        private void CostoaPagar()
        {
            double totalAPagar = 0;
            foreach (DetalleVentas objDetalleVentas in listaDetalleVenta)
            {
                totalAPagar += objDetalleVentas.ValorTotal;
            }
            LblTotalPago.Text = totalAPagar.ToString();
        }

        private void txtEfectivo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Lblcambio.Text = (float.Parse(txtEfectivo.Text) - float.Parse(LblTotalPago.Text)).ToString();
            }
            catch
            {
                Lblcambio.Text = "0";
            }
        }

        private void LblTotalPago_Click(object sender, EventArgs e)
        {
            CostoaPagar();
        }
        private void dgvDetalleVentas_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDetalleVentas.Columns["CantidadProducto"].Index)
            {
                DataGridViewCell cell = dgvDetalleVentas.Rows[e.RowIndex].Cells[e.ColumnIndex];
                int nuevaCantidad;
                if (int.TryParse(cell.Value.ToString(), out nuevaCantidad))
                {
                    string codigoBarras = txtCodigoBarras.Text.Trim();
                    DetalleVentas objDetalleVenta = listaDetalleVenta[e.RowIndex];

                    List<Producto> listaProductos = objNegocioProductos.Consultar(string.Empty, codigoBarras, 1);

                    if (objDetalleVenta.Producto.CantidadDisponibleProducto <= objDetalleVenta.CantidadProducto)
                    {
                        objDetalleVenta.CantidadProducto = objDetalleVenta.Producto.CantidadDisponibleProducto;
                        MessageBox.Show($"No hay la cantidad disponible para este producto solo hay la cantidad de {objDetalleVenta.Producto.CantidadDisponibleProducto} {objDetalleVenta.Producto.NombreProducto}");
                        objDetalleVenta.ValorTotal = objDetalleVenta.ValorUnitario * objDetalleVenta.Producto.CantidadDisponibleProducto;
                    }
                    else
                    {
                        objDetalleVenta.CantidadProducto = nuevaCantidad;
                        objDetalleVenta.ValorTotal = objDetalleVenta.ValorUnitario * objDetalleVenta.CantidadProducto;
                    }

                    CostoaPagar();
                    dgvDetalleVentas.Refresh();
                }
                else
                {
                    MessageBox.Show("Ingrese una Cantidad Valida");
                }
            }

        }
        private void btnAñadirProducto_Click(object sender, EventArgs e)
        {
            string codigoBarras = txtCodigoBarras.Text.Trim();

            if (!string.IsNullOrEmpty(codigoBarras))
            {
                DetalleVentas objDetalleVentas = new DetalleVentas();
                List<Producto> listaProductos = objNegocioProductos.Consultar(string.Empty, codigoBarras, 1);



                if (listaProductos.Count == 1)
                {
                    Producto productoEncontrado = listaProductos[0];

                    DetalleVentas detalleExistente = listaDetalleVenta.FirstOrDefault(elementosdeldgv => elementosdeldgv.Producto.CodigoBarrasProducto == productoEncontrado.CodigoBarrasProducto);

                    if (detalleExistente != null)
                    {
                        detalleExistente.CantidadProducto += 1;
                        detalleExistente.ValorTotal = detalleExistente.ValorUnitario * detalleExistente.CantidadProducto;
                    }
                    else
                    {
                        DetalleVentas nuevoDetalle = new DetalleVentas();
                        nuevoDetalle.Producto = productoEncontrado;
                        nuevoDetalle.CantidadProducto = 1; // Cantidad inicial 1
                        nuevoDetalle.ValorUnitario = productoEncontrado.PrecioProducto;
                        nuevoDetalle.ValorTotal = nuevoDetalle.ValorUnitario * nuevoDetalle.CantidadProducto;

                        listaDetalleVenta.Add(nuevoDetalle);


                    }
                    CostoaPagar();
                    dgvDetalleVentas.DataSource = null;
                    dgvDetalleVentas.DataSource = listaDetalleVenta;
                    txtCodigoBarras.Clear();
                }
                else
                {
                    MessageBox.Show("Verifica si hay productos disponibles o el codigo de barras no existe", "SISTEMA POS");
                    txtCodigoBarras.Clear();
                }


            }
        }

        private void dgvDetalleVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvDetalleVentas.Columns["Eliminar"].Index)
            {
                DetalleVentas objDetalleVentas = (DetalleVentas)dgvDetalleVentas.Rows[e.RowIndex].DataBoundItem;
                listaDetalleVenta.Remove(objDetalleVentas);
                dgvDetalleVentas.DataSource = null;
                dgvDetalleVentas.DataSource = listaDetalleVenta;
                CostoaPagar();
            }
        }

        private void txtCodigoBarras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnAñadirProducto.PerformClick();
        }
    }
}