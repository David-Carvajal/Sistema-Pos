namespace SistemaPOS
{
    partial class FrmUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuario));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cbTipoIdentificacion = new ComboBox();
            cbCargo = new ComboBox();
            txtIdUsuario = new TextBox();
            txtLogin = new TextBox();
            txtContraseña = new TextBox();
            txtTelefono = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            btnGuardar = new Button();
            usuarioBindingSource = new BindingSource(components);
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtNombreCompleto = new TextBox();
            txtCorreo = new TextBox();
            txtNumeroIdentificacion = new TextBox();
            chbHabilitado = new CheckBox();
            btnExportarExcel = new Button();
            dgvUsuario = new DataGridView();
            usuarioBindingSource1 = new BindingSource(components);
            lblMensaje = new Label();
            idUsuarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            NombreCompleto = new DataGridViewTextBoxColumn();
            nombreCargoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nombreUsuarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            CorreoElectronico = new DataGridViewTextBoxColumn();
            contraseñaUsuarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            telefonoUsuarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            NumeroIdentificacion = new DataGridViewTextBoxColumn();
            siglasDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fechaNacimientoUsuarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            habilitadoDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(40, 52);
            label1.Name = "label1";
            label1.Size = new Size(91, 23);
            label1.TabIndex = 0;
            label1.Text = "Id Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(507, 211);
            label2.Name = "label2";
            label2.Size = new Size(157, 23);
            label2.TabIndex = 1;
            label2.Text = "Tipo Identificacion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(970, 52);
            label3.Name = "label3";
            label3.Size = new Size(58, 23);
            label3.TabIndex = 2;
            label3.Text = "Cargo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(40, 124);
            label4.Name = "label4";
            label4.Size = new Size(54, 23);
            label4.TabIndex = 3;
            label4.Text = "Login";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label5.Location = new Point(970, 125);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 4;
            label5.Text = "Contraseña";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label6.Location = new Point(40, 210);
            label6.Name = "label6";
            label6.Size = new Size(79, 23);
            label6.TabIndex = 5;
            label6.Text = "Telefono";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label7.Location = new Point(40, 291);
            label7.Name = "label7";
            label7.Size = new Size(177, 23);
            label7.TabIndex = 6;
            label7.Text = "Fecha de Nacimiento";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            label8.Location = new Point(507, 288);
            label8.Name = "label8";
            label8.Size = new Size(94, 23);
            label8.TabIndex = 7;
            label8.Text = "Habilitado";
            // 
            // cbTipoIdentificacion
            // 
            cbTipoIdentificacion.FormattingEnabled = true;
            cbTipoIdentificacion.Location = new Point(673, 210);
            cbTipoIdentificacion.Name = "cbTipoIdentificacion";
            cbTipoIdentificacion.Size = new Size(256, 28);
            cbTipoIdentificacion.TabIndex = 8;
            // 
            // cbCargo
            // 
            cbCargo.FormattingEnabled = true;
            cbCargo.Location = new Point(1165, 50);
            cbCargo.Name = "cbCargo";
            cbCargo.Size = new Size(256, 28);
            cbCargo.TabIndex = 9;
            // 
            // txtIdUsuario
            // 
            txtIdUsuario.Enabled = false;
            txtIdUsuario.Location = new Point(223, 51);
            txtIdUsuario.Name = "txtIdUsuario";
            txtIdUsuario.Size = new Size(256, 27);
            txtIdUsuario.TabIndex = 10;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(223, 124);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(256, 27);
            txtLogin.TabIndex = 11;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(1165, 121);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(256, 27);
            txtContraseña.TabIndex = 12;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(223, 209);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(256, 27);
            txtTelefono.TabIndex = 13;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(223, 288);
            dtpFechaNacimiento.MinDate = new DateTime(1930, 1, 1, 0, 0, 0, 0);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(256, 27);
            dtpFechaNacimiento.TabIndex = 14;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(814, 284);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(115, 36);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // usuarioBindingSource
            // 
            usuarioBindingSource.DataSource = typeof(SistemaPos.Entidades.Usuario);
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label9.Location = new Point(507, 52);
            label9.Name = "label9";
            label9.Size = new Size(160, 23);
            label9.TabIndex = 18;
            label9.Text = "Nombre Completo";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label10.Location = new Point(507, 124);
            label10.Name = "label10";
            label10.Size = new Size(157, 23);
            label10.TabIndex = 19;
            label10.Text = "Correo Electronico";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label11.Location = new Point(970, 211);
            label11.Name = "label11";
            label11.Size = new Size(189, 23);
            label11.TabIndex = 20;
            label11.Text = "Numero Identificacion";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(673, 51);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(256, 27);
            txtNombreCompleto.TabIndex = 21;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(673, 125);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(256, 27);
            txtCorreo.TabIndex = 22;
            // 
            // txtNumeroIdentificacion
            // 
            txtNumeroIdentificacion.Location = new Point(1165, 210);
            txtNumeroIdentificacion.Name = "txtNumeroIdentificacion";
            txtNumeroIdentificacion.Size = new Size(256, 27);
            txtNumeroIdentificacion.TabIndex = 23;
            // 
            // chbHabilitado
            // 
            chbHabilitado.AutoSize = true;
            chbHabilitado.Location = new Point(673, 291);
            chbHabilitado.Name = "chbHabilitado";
            chbHabilitado.Size = new Size(18, 17);
            chbHabilitado.TabIndex = 24;
            chbHabilitado.UseVisualStyleBackColor = true;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(1458, 330);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(115, 35);
            btnExportarExcel.TabIndex = 25;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // dgvUsuario
            // 
            dgvUsuario.AutoGenerateColumns = false;
            dgvUsuario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuario.Columns.AddRange(new DataGridViewColumn[] { idUsuarioDataGridViewTextBoxColumn, NombreCompleto, nombreCargoDataGridViewTextBoxColumn, nombreUsuarioDataGridViewTextBoxColumn, CorreoElectronico, contraseñaUsuarioDataGridViewTextBoxColumn, telefonoUsuarioDataGridViewTextBoxColumn, NumeroIdentificacion, siglasDataGridViewTextBoxColumn, fechaNacimientoUsuarioDataGridViewTextBoxColumn, habilitadoDataGridViewCheckBoxColumn });
            dgvUsuario.DataSource = usuarioBindingSource1;
            dgvUsuario.Location = new Point(40, 371);
            dgvUsuario.Name = "dgvUsuario";
            dgvUsuario.RowHeadersWidth = 51;
            dgvUsuario.Size = new Size(1533, 188);
            dgvUsuario.TabIndex = 26;
            dgvUsuario.CellClick += dgvUsuario_CellClick;
            // 
            // usuarioBindingSource1
            // 
            usuarioBindingSource1.DataSource = typeof(SistemaPos.Entidades.Usuario);
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.Location = new Point(1222, 330);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(69, 23);
            lblMensaje.TabIndex = 27;
            lblMensaje.Text = "label12";
            lblMensaje.Visible = false;
            // 
            // idUsuarioDataGridViewTextBoxColumn
            // 
            idUsuarioDataGridViewTextBoxColumn.DataPropertyName = "IdUsuario";
            idUsuarioDataGridViewTextBoxColumn.HeaderText = "Id";
            idUsuarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            idUsuarioDataGridViewTextBoxColumn.Name = "idUsuarioDataGridViewTextBoxColumn";
            idUsuarioDataGridViewTextBoxColumn.Width = 80;
            // 
            // NombreCompleto
            // 
            NombreCompleto.DataPropertyName = "NombreCompleto";
            NombreCompleto.HeaderText = "Nombre Completo";
            NombreCompleto.MinimumWidth = 6;
            NombreCompleto.Name = "NombreCompleto";
            NombreCompleto.Width = 200;
            // 
            // nombreCargoDataGridViewTextBoxColumn
            // 
            nombreCargoDataGridViewTextBoxColumn.DataPropertyName = "NombreCargo";
            nombreCargoDataGridViewTextBoxColumn.HeaderText = "NombreCargo";
            nombreCargoDataGridViewTextBoxColumn.MinimumWidth = 6;
            nombreCargoDataGridViewTextBoxColumn.Name = "nombreCargoDataGridViewTextBoxColumn";
            nombreCargoDataGridViewTextBoxColumn.ReadOnly = true;
            nombreCargoDataGridViewTextBoxColumn.Width = 125;
            // 
            // nombreUsuarioDataGridViewTextBoxColumn
            // 
            nombreUsuarioDataGridViewTextBoxColumn.DataPropertyName = "NombreUsuario";
            nombreUsuarioDataGridViewTextBoxColumn.HeaderText = "NombreUsuario";
            nombreUsuarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            nombreUsuarioDataGridViewTextBoxColumn.Name = "nombreUsuarioDataGridViewTextBoxColumn";
            nombreUsuarioDataGridViewTextBoxColumn.Width = 125;
            // 
            // CorreoElectronico
            // 
            CorreoElectronico.DataPropertyName = "CorreoElectronico";
            CorreoElectronico.HeaderText = "Correo";
            CorreoElectronico.MinimumWidth = 6;
            CorreoElectronico.Name = "CorreoElectronico";
            CorreoElectronico.Width = 175;
            // 
            // contraseñaUsuarioDataGridViewTextBoxColumn
            // 
            contraseñaUsuarioDataGridViewTextBoxColumn.DataPropertyName = "ContraseñaUsuario";
            contraseñaUsuarioDataGridViewTextBoxColumn.HeaderText = "Contraseña";
            contraseñaUsuarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            contraseñaUsuarioDataGridViewTextBoxColumn.Name = "contraseñaUsuarioDataGridViewTextBoxColumn";
            contraseñaUsuarioDataGridViewTextBoxColumn.Width = 150;
            // 
            // telefonoUsuarioDataGridViewTextBoxColumn
            // 
            telefonoUsuarioDataGridViewTextBoxColumn.DataPropertyName = "TelefonoUsuario";
            telefonoUsuarioDataGridViewTextBoxColumn.HeaderText = "Telefono";
            telefonoUsuarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            telefonoUsuarioDataGridViewTextBoxColumn.Name = "telefonoUsuarioDataGridViewTextBoxColumn";
            telefonoUsuarioDataGridViewTextBoxColumn.Width = 135;
            // 
            // NumeroIdentificacion
            // 
            NumeroIdentificacion.DataPropertyName = "NumeroIdentificacion";
            NumeroIdentificacion.HeaderText = "Numero Identificacion";
            NumeroIdentificacion.MinimumWidth = 6;
            NumeroIdentificacion.Name = "NumeroIdentificacion";
            NumeroIdentificacion.Width = 140;
            // 
            // siglasDataGridViewTextBoxColumn
            // 
            siglasDataGridViewTextBoxColumn.DataPropertyName = "Siglas";
            siglasDataGridViewTextBoxColumn.HeaderText = "Siglas";
            siglasDataGridViewTextBoxColumn.MinimumWidth = 6;
            siglasDataGridViewTextBoxColumn.Name = "siglasDataGridViewTextBoxColumn";
            siglasDataGridViewTextBoxColumn.ReadOnly = true;
            siglasDataGridViewTextBoxColumn.Width = 125;
            // 
            // fechaNacimientoUsuarioDataGridViewTextBoxColumn
            // 
            fechaNacimientoUsuarioDataGridViewTextBoxColumn.DataPropertyName = "FechaNacimientoUsuario";
            fechaNacimientoUsuarioDataGridViewTextBoxColumn.HeaderText = "Fecha Nacimiento";
            fechaNacimientoUsuarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            fechaNacimientoUsuarioDataGridViewTextBoxColumn.Name = "fechaNacimientoUsuarioDataGridViewTextBoxColumn";
            fechaNacimientoUsuarioDataGridViewTextBoxColumn.Width = 135;
            // 
            // habilitadoDataGridViewCheckBoxColumn
            // 
            habilitadoDataGridViewCheckBoxColumn.DataPropertyName = "Habilitado";
            habilitadoDataGridViewCheckBoxColumn.HeaderText = "Habilitado";
            habilitadoDataGridViewCheckBoxColumn.MinimumWidth = 6;
            habilitadoDataGridViewCheckBoxColumn.Name = "habilitadoDataGridViewCheckBoxColumn";
            habilitadoDataGridViewCheckBoxColumn.Width = 90;
            // 
            // FrmUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(2301, 758);
            Controls.Add(lblMensaje);
            Controls.Add(dgvUsuario);
            Controls.Add(btnExportarExcel);
            Controls.Add(chbHabilitado);
            Controls.Add(txtNumeroIdentificacion);
            Controls.Add(txtCorreo);
            Controls.Add(txtNombreCompleto);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btnGuardar);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtTelefono);
            Controls.Add(txtContraseña);
            Controls.Add(txtLogin);
            Controls.Add(txtIdUsuario);
            Controls.Add(cbCargo);
            Controls.Add(cbTipoIdentificacion);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmUsuario";
            Text = "FrmUsuario";
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource1).EndInit();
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
        private Label label7;
        private Label label8;
        private ComboBox cbTipoIdentificacion;
        private ComboBox cbCargo;
        private TextBox txtIdUsuario;
        private TextBox txtLogin;
        private TextBox txtContraseña;
        private TextBox txtTelefono;
        private DateTimePicker dtpFechaNacimiento;
        private Button btnGuardar;
        private BindingSource usuarioBindingSource;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtNombreCompleto;
        private TextBox txtCorreo;
        private TextBox txtNumeroIdentificacion;
        private CheckBox chbHabilitado;
        private Button btnExportarExcel;
        private DataGridView dgvUsuario;
        private BindingSource usuarioBindingSource1;
        private DataGridViewTextBoxColumn idUsuarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn NombreCompleto;
        private DataGridViewTextBoxColumn nombreCargoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nombreUsuarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn CorreoElectronico;
        private DataGridViewTextBoxColumn contraseñaUsuarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn telefonoUsuarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn NumeroIdentificacion;
        private DataGridViewTextBoxColumn siglasDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fechaNacimientoUsuarioDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn habilitadoDataGridViewCheckBoxColumn;
        private DataGridViewImageColumn Eliminar;
        private Label lblMensaje;
    }
}