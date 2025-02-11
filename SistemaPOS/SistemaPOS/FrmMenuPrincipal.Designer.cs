namespace SistemaPOS
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
            menuStrip1 = new MenuStrip();
            ADMINISTRACIONESToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            cargosToolStripMenuItem = new ToolStripMenuItem();
            formasDePagoToolStripMenuItem = new ToolStripMenuItem();
            tipoDeIdentificaciónToolStripMenuItem = new ToolStripMenuItem();
            consultarFacturasToolStripMenuItem = new ToolStripMenuItem();
            VENTASToolStripMenuItem = new ToolStripMenuItem();
            CLIENTESToolStripMenuItem = new ToolStripMenuItem();
            PRODUCTOSToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Teal;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ADMINISTRACIONESToolStripMenuItem, VENTASToolStripMenuItem, CLIENTESToolStripMenuItem, PRODUCTOSToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 48);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ADMINISTRACIONESToolStripMenuItem
            // 
            ADMINISTRACIONESToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usuariosToolStripMenuItem, cargosToolStripMenuItem, formasDePagoToolStripMenuItem, tipoDeIdentificaciónToolStripMenuItem, consultarFacturasToolStripMenuItem });
            ADMINISTRACIONESToolStripMenuItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ADMINISTRACIONESToolStripMenuItem.ForeColor = Color.White;
            ADMINISTRACIONESToolStripMenuItem.Image = Properties.Resources.icons8_administración_40;
            ADMINISTRACIONESToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            ADMINISTRACIONESToolStripMenuItem.Name = "ADMINISTRACIONESToolStripMenuItem";
            ADMINISTRACIONESToolStripMenuItem.Size = new Size(232, 44);
            ADMINISTRACIONESToolStripMenuItem.Text = "ADMINISTRACIONES";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.Image = Properties.Resources.icons8_usuario_35__1_;
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(269, 28);
            usuariosToolStripMenuItem.Text = "Usuarios";
            usuariosToolStripMenuItem.Click += usuariosToolStripMenuItem_Click;
            // 
            // cargosToolStripMenuItem
            // 
            cargosToolStripMenuItem.Image = Properties.Resources.icons8_orden_de_producción_35;
            cargosToolStripMenuItem.Name = "cargosToolStripMenuItem";
            cargosToolStripMenuItem.Size = new Size(269, 28);
            cargosToolStripMenuItem.Text = "Cargos";
            cargosToolStripMenuItem.Click += cargosToolStripMenuItem_Click;
            // 
            // formasDePagoToolStripMenuItem
            // 
            formasDePagoToolStripMenuItem.Image = Properties.Resources.icons8_cash_35;
            formasDePagoToolStripMenuItem.Name = "formasDePagoToolStripMenuItem";
            formasDePagoToolStripMenuItem.Size = new Size(269, 28);
            formasDePagoToolStripMenuItem.Text = "Formas de Pago";
            formasDePagoToolStripMenuItem.Click += formasDePagoToolStripMenuItem_Click;
            // 
            // tipoDeIdentificaciónToolStripMenuItem
            // 
            tipoDeIdentificaciónToolStripMenuItem.Image = Properties.Resources.icons8_documentos_de_identificación_comprobados_35;
            tipoDeIdentificaciónToolStripMenuItem.Name = "tipoDeIdentificaciónToolStripMenuItem";
            tipoDeIdentificaciónToolStripMenuItem.Size = new Size(269, 28);
            tipoDeIdentificaciónToolStripMenuItem.Text = "Tipo de Identificación";
            tipoDeIdentificaciónToolStripMenuItem.Click += tipoDeIdentificaciónToolStripMenuItem_Click;
            // 
            // consultarFacturasToolStripMenuItem
            // 
            consultarFacturasToolStripMenuItem.Image = Properties.Resources.icons8_facturación_35;
            consultarFacturasToolStripMenuItem.Name = "consultarFacturasToolStripMenuItem";
            consultarFacturasToolStripMenuItem.Size = new Size(269, 28);
            consultarFacturasToolStripMenuItem.Text = "Consultar Facturas";
            consultarFacturasToolStripMenuItem.Click += consultarFacturasToolStripMenuItem_Click;
            // 
            // VENTASToolStripMenuItem
            // 
            VENTASToolStripMenuItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            VENTASToolStripMenuItem.ForeColor = Color.White;
            VENTASToolStripMenuItem.Image = Properties.Resources.icons8_carrito_de_compras_40;
            VENTASToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            VENTASToolStripMenuItem.Name = "VENTASToolStripMenuItem";
            VENTASToolStripMenuItem.Size = new Size(128, 44);
            VENTASToolStripMenuItem.Text = "VENTAS";
            VENTASToolStripMenuItem.Click += VENTASToolStripMenuItem_Click;
            // 
            // CLIENTESToolStripMenuItem
            // 
            CLIENTESToolStripMenuItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CLIENTESToolStripMenuItem.ForeColor = Color.White;
            CLIENTESToolStripMenuItem.Image = Properties.Resources.icons8_clientes_40;
            CLIENTESToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            CLIENTESToolStripMenuItem.Name = "CLIENTESToolStripMenuItem";
            CLIENTESToolStripMenuItem.Size = new Size(140, 44);
            CLIENTESToolStripMenuItem.Text = "CLIENTES";
            CLIENTESToolStripMenuItem.Click += CLIENTESToolStripMenuItem_Click;
            // 
            // PRODUCTOSToolStripMenuItem
            // 
            PRODUCTOSToolStripMenuItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PRODUCTOSToolStripMenuItem.ForeColor = Color.White;
            PRODUCTOSToolStripMenuItem.Image = Properties.Resources.icons8_caja_llena_40;
            PRODUCTOSToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            PRODUCTOSToolStripMenuItem.Name = "PRODUCTOSToolStripMenuItem";
            PRODUCTOSToolStripMenuItem.Size = new Size(166, 44);
            PRODUCTOSToolStripMenuItem.Text = "PRODUCTOS";
            PRODUCTOSToolStripMenuItem.Click += PRODUCTOSToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 16);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(0, 16);
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            MinimizeBox = false;
            Name = "FrmMenuPrincipal";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            FormClosed += FrmMenuPrincipal_FormClosed;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem VENTASToolStripMenuItem;
        private ToolStripMenuItem ADMINISTRACIONESToolStripMenuItem;
        private ToolStripMenuItem CLIENTESToolStripMenuItem;
        private ToolStripMenuItem cargosToolStripMenuItem;
        private ToolStripMenuItem formasDePagoToolStripMenuItem;
        private ToolStripMenuItem tipoDeIdentificaciónToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem PRODUCTOSToolStripMenuItem;
        private StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripMenuItem consultarFacturasToolStripMenuItem;
    }
}