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
    public partial class FrmCliente : Form
    {
        private NegCliente objNegocioCliente;
        private NegTipoIdentificacion objNegocioTipoIdentificacion;
        public Cliente ClienteFactura { get; set; }
        public FrmCliente()
        {
            InitializeComponent();
            objNegocioCliente = new NegCliente();
            objNegocioTipoIdentificacion = new NegTipoIdentificacion();

            CargarGrilla();
            CargarCombos();
        }
        private void CargarGrilla()
        {
            List<Cliente> listaCliente = objNegocioCliente.Consultar(txtNombreClienteFiltro.Text, txtNumeroidentificacionClienteFiltro.Text);
            dgvCliente.DataSource = listaCliente;

        }

        private void CargarCombos()
        {
            List<TipoIdentificacion> listaTipoIdentificacion = objNegocioTipoIdentificacion.Consultar();
            CbTipoIdentificacion.ValueMember = "IdTipoIdentificacion";
            CbTipoIdentificacion.DisplayMember = "Siglas";
            CbTipoIdentificacion.DataSource = listaTipoIdentificacion;
            CbTipoIdentificacion.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente objCliente = new Cliente();

            if (txtIdCliente.Text == "")
                objCliente.IdCliente = 0;
            else
                objCliente.IdCliente = Convert.ToInt32(txtIdCliente.Text);
            objCliente.NombreCliente = txtNombreCliente.Text;
            objCliente.TipoIdentificacion = new TipoIdentificacion();
            objCliente.TipoIdentificacion.IdTipoIdentificacion = Convert.ToInt32(CbTipoIdentificacion.SelectedValue);
            objCliente.NumeroIdentificacion = txtNumeroIdentificacion.Text;
            objCliente.CorreoElectronico = txtCorreoElectronico.Text;
            objCliente.TelefonoCliente = txtTelefonoCliente.Text;


            string mensaje = objNegocioCliente.Guardar(objCliente);

            txtIdCliente.Text = "";
            txtNombreCliente.Text = "";
            CbTipoIdentificacion.Text = "";
            txtNumeroIdentificacion.Text = "";
            txtCorreoElectronico.Text = "";
            txtTelefonoCliente.Text = "";
            MessageBox.Show(mensaje, "SISTEMA POS");
            CargarGrilla();

        }

        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCliente.Rows.Count >= 1 && e.RowIndex != -1)
            {
                Cliente objCliente = (Cliente)dgvCliente.Rows[e.RowIndex].DataBoundItem;
                if (e.ColumnIndex == 7)
                {
                    string mensaje = objNegocioCliente.Eliminar(objCliente.IdCliente);
                    txtIdCliente.Text = "";
                    txtNombreCliente.Text = "";
                    CbTipoIdentificacion.Text = "";
                    txtNumeroIdentificacion.Text = "";
                    txtCorreoElectronico.Text = "";
                    txtTelefonoCliente.Text = "";
                    MessageBox.Show(mensaje, "SISTEMA POS");
                    CargarGrilla();
                }
                else
                {
                    txtIdCliente.Text = objCliente.IdCliente.ToString();
                    txtNombreCliente.Text = objCliente.NombreCliente;
                    CbTipoIdentificacion.SelectedValue = objCliente.TipoIdentificacion.IdTipoIdentificacion;
                    txtNumeroIdentificacion.Text = objCliente.NumeroIdentificacion;
                    txtCorreoElectronico.Text = objCliente.CorreoElectronico;
                    txtTelefonoCliente.Text = objCliente.TelefonoCliente;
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
            exportaraexcel(dgvCliente);
            lblMensaje.Visible = false;
        }

        private void dgvCliente_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ClienteFactura = (Cliente)dgvCliente.Rows[e.RowIndex].DataBoundItem;

            this.Close();


        }

        private void txtxNombreClienteFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void txtNumeroidentificacionClienteFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }
    }
}
