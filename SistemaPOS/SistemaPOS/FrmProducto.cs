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
    public partial class FrmProducto : Form
    {
        private NegProducto objNegocioProducto;
        public FrmProducto()
        {
            InitializeComponent();
            objNegocioProducto = new NegProducto();
            CargarGrilla();
        }
        private void CargarGrilla()
        {
            List<Producto> listaProducto = objNegocioProducto.Consultar(txtNombreFiltro.Text, txtCodigoBarrasFiltro.Text, 0);
            dgvProducto.DataSource = listaProducto;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto objProducto = new Producto();

            if (txtIdProducto.Text == "")
                objProducto.IdProducto = 0;

            else
                objProducto.IdProducto = Convert.ToInt32(txtIdProducto.Text);
            objProducto.NombreProducto = txtNombreProducto.Text;
            objProducto.CodigoBarrasProducto = txtCodigoBarras.Text;
            objProducto.PrecioProducto = Convert.ToInt32(nudPrecioProducto.Value);
            objProducto.CantidadDisponibleProducto = Convert.ToInt32(nudCantidadDisponible.Value);
            objProducto.IvaProducto = Convert.ToInt32(nudIvaProducto.Value);
            objProducto.PorcentajeGanancia = Convert.ToDecimal(nudPorcentajeGanancia.Value);

            string mensaje = objNegocioProducto.Guardar(objProducto);
            txtIdProducto.Text = "";
            txtNombreProducto.Text = "";
            txtCodigoBarras.Text = "";
            nudPrecioProducto.Text = "";
            nudCantidadDisponible.Text = "";
            nudIvaProducto.Text = "";
            nudPorcentajeGanancia.Text = "";

            MessageBox.Show(mensaje, "SISTEMA POS");
            CargarGrilla();
        }

        private void dgvProducto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducto.Rows.Count >= 1 && e.RowIndex != -1)
            {
                Producto objProducto = (Producto)dgvProducto.Rows[e.RowIndex].DataBoundItem;

                if (e.ColumnIndex == 7)
                {
                    string mensaje = objNegocioProducto.Eliminar(objProducto);
                    txtIdProducto.Text = "";
                    txtNombreProducto.Text = "";
                    txtCodigoBarras.Text = "";
                    nudPrecioProducto.Text = "";
                    nudCantidadDisponible.Text = "";
                    nudIvaProducto.Text = "";
                    nudPorcentajeGanancia.Text = "";

                    MessageBox.Show(mensaje, "SISTEMA POS");
                    CargarGrilla();
                }
                else
                {
                    txtIdProducto.Text = objProducto.IdProducto.ToString();
                    txtNombreProducto.Text = objProducto.NombreProducto;
                    txtCodigoBarras.Text = objProducto.CodigoBarrasProducto;
                    nudPrecioProducto.Text = objProducto.PrecioProducto.ToString();
                    nudCantidadDisponible.Text = objProducto.CantidadDisponibleProducto.ToString();
                    nudIvaProducto.Text = objProducto.IvaProducto.ToString();
                    nudPorcentajeGanancia.Text = objProducto.PorcentajeGanancia.ToString();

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
                if (IndiceColumna == 8)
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
                    if (IndiceColumna == 8)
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
            exportaraexcel(dgvProducto);

            lblMensaje.Visible = false;
        }

        private void txtCodigoBarrasFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void txtNombreFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void dgvProducto_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = dgvProducto.Rows[e.RowIndex];

            if (row.Cells["CantidadDisponible"].Value != null)
            {
                int cantidadDisponible = Convert.ToInt32(row.Cells["CantidadDisponible"].Value);

                if (cantidadDisponible == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                }
                else if (cantidadDisponible < 10)
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.Green;

                }
            }

        }
    }
}
