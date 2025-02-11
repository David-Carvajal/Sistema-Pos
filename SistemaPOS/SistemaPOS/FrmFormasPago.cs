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
    public partial class FrmFormasPago : Form
    {
        private NegFormasPago objNegocioFormasPago;
        public FrmFormasPago()
        {
            InitializeComponent();
            objNegocioFormasPago = new NegFormasPago();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            List<FormasPago> listaFormasPagos = objNegocioFormasPago.Consultar();
            dgvFormasPago.DataSource = listaFormasPagos;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FormasPago objFormasPago = new FormasPago();

            if (txtIdFormasPago.Text == "")
                objFormasPago.IdFormaPago = 0;

            else

                objFormasPago.IdFormaPago = Convert.ToInt32(txtIdFormasPago.Text);
            objFormasPago.NombreMetodoPago = txtNombreMetodoPago.Text;

            string mensaje = objNegocioFormasPago.Guardar(objFormasPago);
            txtIdFormasPago.Text = "";
            txtNombreMetodoPago.Text = "";

            MessageBox.Show(mensaje, "SISTEMA POS");

            CargarGrilla();
        }

        private void dgvFormasPago_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvFormasPago.Rows.Count >= 1 && e.RowIndex != -1)
            {
                FormasPago objFormasPago = (FormasPago)dgvFormasPago.Rows[e.RowIndex].DataBoundItem;
                if (e.ColumnIndex == 2)
                {
                    string mensaje = objNegocioFormasPago.Eliminar(objFormasPago);
                    txtIdFormasPago.Text = "";
                    txtNombreMetodoPago.Text = "";
                    MessageBox.Show(mensaje, "SISTEMA POS");
                    CargarGrilla();

                }
                else
                {
                    txtIdFormasPago.Text = objFormasPago.IdFormaPago.ToString();
                    txtNombreMetodoPago.Text = objFormasPago.NombreMetodoPago;
                }
            }
        }

        public void exportaraexcel(DataGridView tabla)
        {

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();

            excel.Application.Workbooks.Add(true);

            int IndiceColumna = 0;

            foreach (DataGridViewColumn col in tabla.Columns)
            {

                IndiceColumna++;
                if (IndiceColumna == 3) 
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
                    
                    if (IndiceColumna == 3)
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
            exportaraexcel(dgvFormasPago);
            lblMensaje.Visible = false;   
        }
    }
}
