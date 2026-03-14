using SistemaPos.Entidades;
using SistemaPos.Negocio;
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
    public partial class FrmUsuario : Form
    {
        private NegUsuario objNegocioUsuario;
        private NegTipoIdentificacion objNegocioTipoIdentificacion;
        private NegCargo objNegocioCargo;
        public FrmUsuario()
        {
            InitializeComponent();
            objNegocioUsuario = new NegUsuario();
            objNegocioTipoIdentificacion = new NegTipoIdentificacion();
            objNegocioCargo = new NegCargo();

            CargarCombos();
            CargarGrilla();
        }
        private void CargarGrilla()
        {
            List<Usuario> listaUsuario = objNegocioUsuario.Consultar(string.Empty, true);
            dgvUsuario.DataSource = listaUsuario;
        }

        private void CargarCombos()
        {
            List<TipoIdentificacion> listaTipoIdentificacion = objNegocioTipoIdentificacion.Consultar();
            cbTipoIdentificacion.ValueMember = "IdTipoIdentificacion";
            cbTipoIdentificacion.DisplayMember = "Siglas";
            cbTipoIdentificacion.DataSource = listaTipoIdentificacion;
            cbTipoIdentificacion.SelectedIndex = -1;

            List<Cargo> listaCargo = objNegocioCargo.Consultar();
            cbCargo.ValueMember = "IdCargo";
            cbCargo.DisplayMember = "NombreTipoCargo";
            cbCargo.DataSource = listaCargo;
            cbCargo.SelectedIndex = -1;

        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario objUsuario = new Usuario();
            if (txtIdUsuario.Text == "")

                objUsuario.IdUsuario = 0;

            else
                objUsuario.IdUsuario = Convert.ToInt32(txtIdUsuario.Text);
            objUsuario.TipoIdentificacion = new TipoIdentificacion();
            objUsuario.TipoIdentificacion.IdTipoIdentificacion = Convert.ToInt32(cbTipoIdentificacion.SelectedValue);
            objUsuario.Cargo = new Cargo();
            objUsuario.Cargo.IdCargo = Convert.ToInt32(cbCargo.SelectedValue);
            objUsuario.NombreUsuario = txtLogin.Text;
            objUsuario.ContraseñaUsuario = txtContraseña.Text;
            objUsuario.TelefonoUsuario = txtTelefono.Text;
            objUsuario.FechaNacimientoUsuario = dtpFechaNacimiento.Value;
            objUsuario.Habilitado = Convert.ToBoolean(chbHabilitado.Checked);
            objUsuario.NombreCompleto = txtNombreCompleto.Text;
            objUsuario.CorreoElectronico = txtCorreo.Text;
            objUsuario.NumeroIdentificacion = txtNumeroIdentificacion.Text;

            string mensaje = objNegocioUsuario.Guardar(objUsuario);
            txtIdUsuario.Text = "";
            cbTipoIdentificacion.Text = "";
            cbCargo.Text = "";
            txtLogin.Text = "";
            txtContraseña.Text = "";
            txtTelefono.Text = "";
            dtpFechaNacimiento.Text = "";
            chbHabilitado.Text = "";
            txtNombreCompleto.Text = "";
            txtCorreo.Text = "";
            txtNumeroIdentificacion.Text = "";
            MessageBox.Show(mensaje, "SISTEMA POS");
            CargarGrilla();

        }
        private void dgvUsuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgvUsuario.Rows.Count >= 1 && e.RowIndex != -1)
            {
                Usuario objUsuario = (Usuario)dgvUsuario.Rows[e.RowIndex].DataBoundItem;
               
                    cbCargo.SelectedIndex = -1;
                    cbTipoIdentificacion.SelectedIndex = -1;

                    txtIdUsuario.Text = objUsuario.IdUsuario.ToString();
                    cbTipoIdentificacion.SelectedValue = objUsuario.TipoIdentificacion.IdTipoIdentificacion;
                    cbCargo.SelectedValue = objUsuario.Cargo.IdCargo;
                    txtLogin.Text = objUsuario.NombreUsuario;
                    txtContraseña.Text = objUsuario.ContraseñaUsuario;
                    txtTelefono.Text = objUsuario.TelefonoUsuario;
                    dtpFechaNacimiento.Value = objUsuario.FechaNacimientoUsuario;
                    chbHabilitado.Checked = objUsuario.Habilitado;
                    txtNombreCompleto.Text = objUsuario.NombreCompleto;
                    txtCorreo.Text = objUsuario.CorreoElectronico;
                    txtNumeroIdentificacion.Text = objUsuario.NumeroIdentificacion;
                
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
                if (IndiceColumna == 12)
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
                    if (IndiceColumna == 12)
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
            exportaraexcel(dgvUsuario);

            lblMensaje.Visible = false;         
        }
    }
}
