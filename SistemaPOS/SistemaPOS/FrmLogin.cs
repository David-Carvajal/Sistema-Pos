using Microsoft.IdentityModel.Tokens;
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
    public partial class FrmLogin : Form
    {
        private List<Usuario> listaUsuario = new List<Usuario>();
        Usuario usuario = new Usuario();
        NegUsuario objNegUsuario = new NegUsuario();
        public FrmLogin()
        {
            listaUsuario = new List<Usuario>();
            usuario = new Usuario();
            objNegUsuario = new NegUsuario();
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string mensaje = "";
            Usuario usuario = objNegUsuario.Validar(txtUsuario.Text, txtContraseña.Text, ref mensaje);
            if (mensaje.IsNullOrEmpty())
            {
                FrmMenuPrincipal frmMenuPrincipal = new FrmMenuPrincipal();
                frmMenuPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(mensaje);
                txtUsuario.Text = "";
                txtContraseña.Text = "";
            }

        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
