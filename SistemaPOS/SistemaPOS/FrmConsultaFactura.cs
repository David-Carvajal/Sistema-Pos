using SistemaPos.Entidades;
using SistemaPos.Negocio;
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
    public partial class FrmConsultaFactura : Form
    {

        private NegFacturacionVentas objNegocioFacturacionVentas;
        private NegFormasPago objNegocioFormasPago;
        private NegUsuario objNegocioUsuario;
        public FrmConsultaFactura()
        {
            InitializeComponent();
            objNegocioFacturacionVentas = new NegFacturacionVentas();
            objNegocioFormasPago = new NegFormasPago();
            objNegocioUsuario = new NegUsuario();
            CargarCombos();
            CargarGrilla(); 
        }

        private void CargarGrilla()
        {
            List<FacturacionVentas> listaFacturacionVentas = objNegocioFacturacionVentas.Consultar(txtCliente.Text, Convert.ToInt32(cbformasPago.SelectedValue), Convert.ToInt32(cbUsuario.SelectedValue), dtpFechaInicio.Value, dtpFechaFin.Value);
            dgvFacturacionVentas.DataSource = listaFacturacionVentas;
        }
        private void CargarCombos()
        {
            List<FormasPago> listaFormasdePago = objNegocioFormasPago.Consultar(true);
            cbformasPago.ValueMember = "IdFormaPago";
            cbformasPago.DisplayMember = "NombreMetodoPago";
            cbformasPago.DataSource = listaFormasdePago;
            cbformasPago.SelectedIndex = 0;

            List<Usuario> listaUsuario = objNegocioUsuario.Consultar(string.Empty,true);
            cbUsuario.ValueMember = "IdUsuario";
            cbUsuario.DisplayMember = "NombreUsuario";
            cbUsuario.DataSource = listaUsuario;
            cbUsuario.SelectedIndex = 0;
        }


        public void exportarexcel(DataGridView tabla)
        {

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();

            excel.Application.Workbooks.Add(true);

            int IndiceColumna = 0;

            foreach (DataGridViewColumn col in tabla.Columns)
            {

                IndiceColumna++;
                if (IndiceColumna == 10)
                {
                    break;
                }

                excel.Cells[1, IndiceColumna] = col.Name;

            }

            int IndeceFila = 0;

            foreach (DataGridViewRow row in tabla.Rows)
            {

                IndeceFila++;

                IndiceColumna = 0;

                foreach (DataGridViewColumn col in tabla.Columns)
                {

                    IndiceColumna++;
                    if (IndiceColumna == 10)
                    {
                        break;
                    }
                    excel.Cells[IndeceFila + 1, IndiceColumna] = row.Cells[col.Name].Value;

                }

            }

            excel.Visible = true;


        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = true;
            lblMensaje.Text = "Estamos exportando los datos";
            exportarexcel(dgvFacturacionVentas);

            lblMensaje.Visible = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            FrmFacturacionVentas frmFacturacionVentas = new FrmFacturacionVentas();
            frmFacturacionVentas.ShowDialog();
            
        }
    }
}
