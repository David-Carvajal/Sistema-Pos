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
    public partial class FrmMenuPrincipal : Form
    {

        Usuario usuario = new Usuario();
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            usuario = new Usuario();
            toolStripStatusLabel2.Text = SesionUsuario.usuarioActual.NombreUsuario;
        }

        private void VENTASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFacturacionVentas frmFacturacionVentas = new FrmFacturacionVentas();
            frmFacturacionVentas.MdiParent = this;
            frmFacturacionVentas.StartPosition = FormStartPosition.Manual;
            frmFacturacionVentas.Show();
        }

        private void CLIENTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCliente frmCliente = new FrmCliente();
            frmCliente.MdiParent = this;
            frmCliente.StartPosition = FormStartPosition.Manual;
            frmCliente.Show();
        }

        private void PRODUCTOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProducto frmProducto = new FrmProducto();
            frmProducto.MdiParent = this;
            frmProducto.StartPosition = FormStartPosition.Manual;
            frmProducto.Show();
        }

        private void cargosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCargos frmCargos = new FrmCargos();
            frmCargos.MdiParent = this;
            frmCargos.StartPosition = FormStartPosition.Manual;
            frmCargos.Show();
        }

        private void formasDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFormasPago frmFormasPago = new FrmFormasPago();
            frmFormasPago.MdiParent = this;
            frmFormasPago.StartPosition = FormStartPosition.Manual;
            frmFormasPago.Show();
        }

        private void tipoDeIdentificaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTipoIdentificacion frmTipoIdentificacion = new FrmTipoIdentificacion();
            frmTipoIdentificacion.MdiParent = this;
            frmTipoIdentificacion.StartPosition = FormStartPosition.Manual;
            frmTipoIdentificacion.Show();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuario frmUsuario = new FrmUsuario();
            frmUsuario.MdiParent = this;
            frmUsuario.StartPosition = FormStartPosition.Manual;
            frmUsuario.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToString();
        }

        private void consultarFacturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConsultaFactura frmConsultaFactura = new FrmConsultaFactura();
            frmConsultaFactura.MdiParent = this;
            frmConsultaFactura.StartPosition = FormStartPosition.Manual;
            frmConsultaFactura.Show();
        }

        private void FrmMenuPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
