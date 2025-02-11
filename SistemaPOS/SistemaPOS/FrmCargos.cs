using SistemaPos.Entidades;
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
    public partial class FrmCargos : Form
    {
        private NegCargo objNegocioCargo;

        public FrmCargos()
        {
            InitializeComponent();
            objNegocioCargo = new NegCargo();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            List<Cargo> listaCargos = objNegocioCargo.Consultar();
            dgvCargos.DataSource = listaCargos;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cargo objCargo = new Cargo();

            if (txtId.Text == "")
                objCargo.IdCargo = 0;
            else
                objCargo.IdCargo = Convert.ToInt32(txtId.Text);

            objCargo.NombreTipoCargo = txtNombre.Text;

            string mensaje = objNegocioCargo.Guardar(objCargo);
            txtId.Text = "";
            txtNombre.Text = "";

            MessageBox.Show(mensaje, "SISTEMA POS");
            CargarGrilla();
        }
        private void dgvCargos_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgvCargos.Rows.Count >= 1 && e.RowIndex != -1)
            {
                Cargo objCargo = (Cargo)dgvCargos.Rows[e.RowIndex].DataBoundItem;


                if (e.ColumnIndex == 2)
                {
                    string mensaje = objNegocioCargo.Eliminar(objCargo);

                    txtId.Text = "";
                    txtNombre.Text = "";


                    MessageBox.Show(mensaje, "SISTEMA POS");
                    CargarGrilla();

                }
                else
                {
                    txtId.Text = objCargo.IdCargo.ToString();
                    txtNombre.Text = objCargo.NombreTipoCargo;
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
            exportaraexcel(dgvCargos);

            lblMensaje.Visible = false;
        }

        private void FrmCargos_Load(object sender, EventArgs e)
        {

        }
    }
}