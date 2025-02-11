namespace SistemaPOS
{
    partial class FrmCliente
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCliente));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtIdCliente = new TextBox();
            txtNombreCliente = new TextBox();
            txtNumeroIdentificacion = new TextBox();
            txtCorreoElectronico = new TextBox();
            txtTelefonoCliente = new TextBox();
            btnGuardar = new Button();
            dgvCliente = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            NombreCliente = new DataGridViewTextBoxColumn();
            Siglas = new DataGridViewTextBoxColumn();
            NumeroIdentificacion = new DataGridViewTextBoxColumn();
            Correo = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            NombreUsuario = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewImageColumn();
            clienteBindingSource = new BindingSource(components);
            CbTipoIdentificacion = new ComboBox();
            clienteBindingSource3 = new BindingSource(components);
            btnExportarExcel = new Button();
            lblMensaje = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtNumeroidentificacionClienteFiltro = new TextBox();
            label9 = new Label();
            txtNombreClienteFiltro = new TextBox();
            label8 = new Label();
            btnBuscarF = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCliente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource3).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(68, 26);
            label1.Name = "label1";
            label1.Size = new Size(69, 19);
            label1.TabIndex = 0;
            label1.Text = "Id Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(563, 27);
            label2.Name = "label2";
            label2.Size = new Size(110, 19);
            label2.TabIndex = 1;
            label2.Text = "Nombre Cliente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = Color.Teal;
            label3.Location = new Point(1082, 28);
            label3.Name = "label3";
            label3.Size = new Size(126, 19);
            label3.TabIndex = 2;
            label3.Text = "Tipo Identificacion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.Teal;
            label4.Location = new Point(5, 57);
            label4.Name = "label4";
            label4.Size = new Size(151, 19);
            label4.TabIndex = 3;
            label4.Text = "Numero Identificacion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = Color.Teal;
            label5.Location = new Point(544, 62);
            label5.Name = "label5";
            label5.Size = new Size(126, 19);
            label5.TabIndex = 4;
            label5.Text = "Correo Electronico";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = Color.Teal;
            label6.Location = new Point(1097, 59);
            label6.Name = "label6";
            label6.Size = new Size(112, 19);
            label6.TabIndex = 5;
            label6.Text = "Telefono Cliente";
            // 
            // txtIdCliente
            // 
            txtIdCliente.BackColor = Color.Teal;
            txtIdCliente.Enabled = false;
            txtIdCliente.ForeColor = Color.Black;
            txtIdCliente.Location = new Point(169, 22);
            txtIdCliente.Margin = new Padding(3, 2, 3, 2);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(224, 26);
            txtIdCliente.TabIndex = 1;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.BackColor = Color.Teal;
            txtNombreCliente.ForeColor = Color.White;
            txtNombreCliente.Location = new Point(686, 23);
            txtNombreCliente.Margin = new Padding(3, 2, 3, 2);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(224, 26);
            txtNombreCliente.TabIndex = 2;
            // 
            // txtNumeroIdentificacion
            // 
            txtNumeroIdentificacion.BackColor = Color.Teal;
            txtNumeroIdentificacion.ForeColor = Color.White;
            txtNumeroIdentificacion.Location = new Point(169, 57);
            txtNumeroIdentificacion.Margin = new Padding(3, 2, 3, 2);
            txtNumeroIdentificacion.Name = "txtNumeroIdentificacion";
            txtNumeroIdentificacion.Size = new Size(224, 26);
            txtNumeroIdentificacion.TabIndex = 4;
            // 
            // txtCorreoElectronico
            // 
            txtCorreoElectronico.BackColor = Color.Teal;
            txtCorreoElectronico.ForeColor = Color.White;
            txtCorreoElectronico.Location = new Point(686, 59);
            txtCorreoElectronico.Margin = new Padding(3, 2, 3, 2);
            txtCorreoElectronico.Name = "txtCorreoElectronico";
            txtCorreoElectronico.Size = new Size(224, 26);
            txtCorreoElectronico.TabIndex = 5;
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.BackColor = Color.Teal;
            txtTelefonoCliente.ForeColor = Color.White;
            txtTelefonoCliente.Location = new Point(1224, 58);
            txtTelefonoCliente.Margin = new Padding(3, 2, 3, 2);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.Size = new Size(224, 26);
            txtTelefonoCliente.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.Teal;
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(292, 96);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(101, 32);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvCliente
            // 
            dgvCliente.AutoGenerateColumns = false;
            dgvCliente.BackgroundColor = Color.Teal;
            dgvCliente.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkCyan;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.PaleTurquoise;
            dataGridViewCellStyle1.SelectionForeColor = Color.LightSeaGreen;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCliente.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCliente.Columns.AddRange(new DataGridViewColumn[] { Id, NombreCliente, Siglas, NumeroIdentificacion, Correo, Telefono, NombreUsuario, Column1 });
            dgvCliente.DataSource = clienteBindingSource;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Teal;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = Color.PaleTurquoise;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCliente.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCliente.GridColor = Color.Aquamarine;
            dgvCliente.Location = new Point(521, 370);
            dgvCliente.Margin = new Padding(3, 2, 3, 2);
            dgvCliente.Name = "dgvCliente";
            dgvCliente.RowHeadersWidth = 51;
            dgvCliente.Size = new Size(948, 239);
            dgvCliente.TabIndex = 15;
            dgvCliente.CellClick += dgvCliente_CellClick;
            dgvCliente.CellDoubleClick += dgvCliente_CellDoubleClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "IdCliente";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // NombreCliente
            // 
            NombreCliente.DataPropertyName = "NombreCliente";
            NombreCliente.HeaderText = "Nombre Cliente";
            NombreCliente.MinimumWidth = 6;
            NombreCliente.Name = "NombreCliente";
            NombreCliente.Width = 125;
            // 
            // Siglas
            // 
            Siglas.DataPropertyName = "Siglas";
            Siglas.HeaderText = "Siglas";
            Siglas.MinimumWidth = 6;
            Siglas.Name = "Siglas";
            Siglas.ReadOnly = true;
            Siglas.Width = 125;
            // 
            // NumeroIdentificacion
            // 
            NumeroIdentificacion.DataPropertyName = "NumeroIdentificacion";
            NumeroIdentificacion.HeaderText = "Numero Identificacion";
            NumeroIdentificacion.MinimumWidth = 6;
            NumeroIdentificacion.Name = "NumeroIdentificacion";
            NumeroIdentificacion.Width = 125;
            // 
            // Correo
            // 
            Correo.DataPropertyName = "CorreoElectronico";
            Correo.HeaderText = "CorreoElectronico";
            Correo.MinimumWidth = 6;
            Correo.Name = "Correo";
            Correo.Width = 155;
            // 
            // Telefono
            // 
            Telefono.DataPropertyName = "TelefonoCliente";
            Telefono.HeaderText = "Telefono";
            Telefono.MinimumWidth = 6;
            Telefono.Name = "Telefono";
            Telefono.Width = 125;
            // 
            // NombreUsuario
            // 
            NombreUsuario.DataPropertyName = "NombreUsuario";
            NombreUsuario.HeaderText = "Vendedor";
            NombreUsuario.MinimumWidth = 6;
            NombreUsuario.Name = "NombreUsuario";
            NombreUsuario.ReadOnly = true;
            NombreUsuario.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Eliminar";
            Column1.Image = Properties.Resources.IconoEliminar2_30;
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // clienteBindingSource
            // 
            clienteBindingSource.DataSource = typeof(SistemaPos.Entidades.Cliente);
            // 
            // CbTipoIdentificacion
            // 
            CbTipoIdentificacion.BackColor = Color.Teal;
            CbTipoIdentificacion.ForeColor = Color.White;
            CbTipoIdentificacion.FormattingEnabled = true;
            CbTipoIdentificacion.Items.AddRange(new object[] { "Cedula ", "Pasaporte" });
            CbTipoIdentificacion.Location = new Point(1224, 25);
            CbTipoIdentificacion.Margin = new Padding(3, 2, 3, 2);
            CbTipoIdentificacion.Name = "CbTipoIdentificacion";
            CbTipoIdentificacion.Size = new Size(224, 27);
            CbTipoIdentificacion.TabIndex = 3;
            // 
            // clienteBindingSource3
            // 
            clienteBindingSource3.DataSource = typeof(SistemaPos.Entidades.Cliente);
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.BackColor = Color.White;
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.ForeColor = Color.Teal;
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(1368, 340);
            btnExportarExcel.Margin = new Padding(3, 2, 3, 2);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(101, 26);
            btnExportarExcel.TabIndex = 8;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = false;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = Color.Teal;
            lblMensaje.Location = new Point(1026, 344);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(50, 19);
            lblMensaje.TabIndex = 18;
            lblMensaje.Text = "label7";
            lblMensaje.Visible = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtIdCliente);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(CbTipoIdentificacion);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(txtNumeroIdentificacion);
            groupBox1.Controls.Add(txtTelefonoCliente);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombreCliente);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtCorreoElectronico);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Teal;
            groupBox1.Location = new Point(32, 58);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(1483, 146);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agregar usuario";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtNumeroidentificacionClienteFiltro);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtNombreClienteFiltro);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(btnBuscarF);
            groupBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.Teal;
            groupBox2.Location = new Point(32, 216);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(1483, 94);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            groupBox2.Text = "Filtros";
            // 
            // txtNumeroidentificacionClienteFiltro
            // 
            txtNumeroidentificacionClienteFiltro.BackColor = Color.Teal;
            txtNumeroidentificacionClienteFiltro.ForeColor = Color.White;
            txtNumeroidentificacionClienteFiltro.Location = new Point(647, 37);
            txtNumeroidentificacionClienteFiltro.Margin = new Padding(3, 2, 3, 2);
            txtNumeroidentificacionClienteFiltro.Name = "txtNumeroidentificacionClienteFiltro";
            txtNumeroidentificacionClienteFiltro.Size = new Size(221, 26);
            txtNumeroidentificacionClienteFiltro.TabIndex = 22;
            txtNumeroidentificacionClienteFiltro.TextChanged += txtNumeroidentificacionClienteFiltro_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.Location = new Point(452, 39);
            label9.Name = "label9";
            label9.Size = new Size(174, 19);
            label9.TabIndex = 21;
            label9.Text = "Número de Iidentificación";
            // 
            // txtNombreClienteFiltro
            // 
            txtNombreClienteFiltro.BackColor = Color.Teal;
            txtNombreClienteFiltro.ForeColor = Color.White;
            txtNombreClienteFiltro.Location = new Point(178, 37);
            txtNombreClienteFiltro.Margin = new Padding(3, 2, 3, 2);
            txtNombreClienteFiltro.Name = "txtNombreClienteFiltro";
            txtNombreClienteFiltro.Size = new Size(223, 26);
            txtNombreClienteFiltro.TabIndex = 20;
            txtNombreClienteFiltro.TextChanged += txtxNombreClienteFiltro_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(54, 41);
            label8.Name = "label8";
            label8.Size = new Size(110, 19);
            label8.TabIndex = 19;
            label8.Text = "Nombre Cliente";
            // 
            // btnBuscarF
            // 
            btnBuscarF.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBuscarF.Image = Properties.Resources.icons8_google_web_search_30;
            btnBuscarF.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarF.Location = new Point(943, 30);
            btnBuscarF.Margin = new Padding(3, 2, 3, 2);
            btnBuscarF.Name = "btnBuscarF";
            btnBuscarF.Size = new Size(101, 37);
            btnBuscarF.TabIndex = 18;
            btnBuscarF.Text = "Buscar";
            btnBuscarF.TextAlign = ContentAlignment.MiddleRight;
            btnBuscarF.UseVisualStyleBackColor = true;
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1648, 638);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblMensaje);
            Controls.Add(btnExportarExcel);
            Controls.Add(dgvCliente);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmCliente";
            Text = "FrmCliente";
            ((System.ComponentModel.ISupportInitialize)dgvCliente).EndInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource3).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtIdCliente;
        private TextBox txtNombreCliente;
        private TextBox txtNumeroIdentificacion;
        private TextBox txtCorreoElectronico;
        private TextBox txtTelefonoCliente;
        private Button btnGuardar;
        private DataGridView dgvCliente;
        private ComboBox CbTipoIdentificacion;
        private DataGridViewTextBoxColumn usuarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private BindingSource clienteBindingSource;
        private BindingSource clienteBindingSource3;
        private Button btnExportarExcel;
        private Label lblMensaje;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NombreCliente;
        private DataGridViewTextBoxColumn Siglas;
        private DataGridViewTextBoxColumn NumeroIdentificacion;
        private DataGridViewTextBoxColumn Correo;
        private DataGridViewTextBoxColumn Telefono;
        private DataGridViewTextBoxColumn NombreUsuario;
        private DataGridViewImageColumn Column1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnBuscarF;
        private TextBox txtNumeroidentificacionClienteFiltro;
        private Label label9;
        private TextBox txtNombreClienteFiltro;
        private Label label8;
    }
}