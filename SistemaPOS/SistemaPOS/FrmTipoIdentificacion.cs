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
    public partial class FrmTipoIdentificacion : Form
    {
        private NegTipoIdentificacion objNegocioTipoIdentificacion;
        public FrmTipoIdentificacion()
        {
            InitializeComponent();
            objNegocioTipoIdentificacion = new NegTipoIdentificacion();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            List<TipoIdentificacion> listaTipoIdentificacion = objNegocioTipoIdentificacion.Consultar();
            dgvTipoIdentificacion.DataSource = listaTipoIdentificacion;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            TipoIdentificacion objTipoIdentificacion = new TipoIdentificacion();
            if (txtIdTipoIdentificacion.Text == "")

                objTipoIdentificacion.IdTipoIdentificacion = 0;

            else
                objTipoIdentificacion.IdTipoIdentificacion = Convert.ToInt32(txtIdTipoIdentificacion.Text);
            objTipoIdentificacion.NombreTipoIdentificacion = txtNombreTipoIdentificacion.Text;
            objTipoIdentificacion.Siglas = txtSiglas.Text;

            string mensaje = objNegocioTipoIdentificacion.Guardar(objTipoIdentificacion);

            txtIdTipoIdentificacion.Text = "";
            txtNombreTipoIdentificacion.Text = "";
            txtSiglas.Text = "";

            MessageBox.Show(mensaje, "SISTEMA POS");

            CargarGrilla();
        }

        private void dgvTipoIdentificacion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTipoIdentificacion.Rows.Count >= 1 && e.RowIndex != -1)
            {
                TipoIdentificacion objTipoIdentificacion = (TipoIdentificacion)dgvTipoIdentificacion.Rows[e.RowIndex].DataBoundItem;

                if (e.ColumnIndex == 3)
                {
                    string mensaje = objNegocioTipoIdentificacion.Eliminar(objTipoIdentificacion);

                    txtIdTipoIdentificacion.Text = "";
                    txtNombreTipoIdentificacion.Text = "";
                    txtSiglas.Text = "";

                    MessageBox.Show(mensaje, "SISTEMA POS");
                    CargarGrilla();
                }

                else
                {
                    txtIdTipoIdentificacion.Text = objTipoIdentificacion.IdTipoIdentificacion.ToString();
                    txtNombreTipoIdentificacion.Text = objTipoIdentificacion.NombreTipoIdentificacion;
                    txtSiglas.Text = objTipoIdentificacion.Siglas;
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
                if (IndiceColumna == 4)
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
                    if (IndiceColumna == 4)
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
            exportaraexcel(dgvTipoIdentificacion);

            lblMensaje.Visible = false;
            
        }
    }
}
