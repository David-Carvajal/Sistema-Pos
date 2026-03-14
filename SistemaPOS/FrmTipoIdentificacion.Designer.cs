namespace SistemaPOS
{
    partial class FrmTipoIdentificacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTipoIdentificacion));
            label1 = new Label();
            label2 = new Label();
            btnGuardar = new Button();
            txtNombreTipoIdentificacion = new TextBox();
            txtIdTipoIdentificacion = new TextBox();
            label3 = new Label();
            txtSiglas = new TextBox();
            dgvTipoIdentificacion = new DataGridView();
            tipoIdentificacionBindingSource = new BindingSource(components);
            btnExportarExcel = new Button();
            lblMensaje = new Label();
            Id = new DataGridViewTextBoxColumn();
            TipoIdentificacion = new DataGridViewTextBoxColumn();
            Siglas = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTipoIdentificacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tipoIdentificacionBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 35);
            label1.Name = "label1";
            label1.Size = new Size(182, 23);
            label1.TabIndex = 0;
            label1.Text = "Id Tipo Identificacion ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(502, 35);
            label2.Name = "label2";
            label2.Size = new Size(227, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombre Tipo Identificacion";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(502, 97);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(115, 35);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombreTipoIdentificacion
            // 
            txtNombreTipoIdentificacion.Location = new Point(735, 34);
            txtNombreTipoIdentificacion.Name = "txtNombreTipoIdentificacion";
            txtNombreTipoIdentificacion.Size = new Size(256, 27);
            txtNombreTipoIdentificacion.TabIndex = 4;
            // 
            // txtIdTipoIdentificacion
            // 
            txtIdTipoIdentificacion.Enabled = false;
            txtIdTipoIdentificacion.Location = new Point(222, 34);
            txtIdTipoIdentificacion.Name = "txtIdTipoIdentificacion";
            txtIdTipoIdentificacion.Size = new Size(256, 27);
            txtIdTipoIdentificacion.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(34, 109);
            label3.Name = "label3";
            label3.Size = new Size(56, 23);
            label3.TabIndex = 6;
            label3.Text = "Siglas";
            // 
            // txtSiglas
            // 
            txtSiglas.Location = new Point(222, 108);
            txtSiglas.Name = "txtSiglas";
            txtSiglas.Size = new Size(256, 27);
            txtSiglas.TabIndex = 7;
            // 
            // dgvTipoIdentificacion
            // 
            dgvTipoIdentificacion.AutoGenerateColumns = false;
            dgvTipoIdentificacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipoIdentificacion.Columns.AddRange(new DataGridViewColumn[] { Id, TipoIdentificacion, Siglas, Column1 });
            dgvTipoIdentificacion.DataSource = tipoIdentificacionBindingSource;
            dgvTipoIdentificacion.Location = new Point(407, 210);
            dgvTipoIdentificacion.Name = "dgvTipoIdentificacion";
            dgvTipoIdentificacion.RowHeadersWidth = 51;
            dgvTipoIdentificacion.Size = new Size(584, 228);
            dgvTipoIdentificacion.TabIndex = 8;
            dgvTipoIdentificacion.CellClick += dgvTipoIdentificacion_CellClick;
            // 
            // tipoIdentificacionBindingSource
            // 
            tipoIdentificacionBindingSource.DataSource = typeof(SistemaPos.Entidades.TipoIdentificacion);
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(876, 169);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(115, 35);
            btnExportarExcel.TabIndex = 9;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.Location = new Point(582, 175);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(59, 23);
            lblMensaje.TabIndex = 10;
            lblMensaje.Text = "label4";
            lblMensaje.Visible = false;
            // 
            // Id
            // 
            Id.DataPropertyName = "IdTipoIdentificacion";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // TipoIdentificacion
            // 
            TipoIdentificacion.DataPropertyName = "NombreTipoIdentificacion";
            TipoIdentificacion.HeaderText = "Tipo Identificacion";
            TipoIdentificacion.MinimumWidth = 6;
            TipoIdentificacion.Name = "TipoIdentificacion";
            TipoIdentificacion.Width = 155;
            // 
            // Siglas
            // 
            Siglas.DataPropertyName = "Siglas";
            Siglas.HeaderText = "Siglas";
            Siglas.MinimumWidth = 6;
            Siglas.Name = "Siglas";
            Siglas.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Eliminar";
            Column1.Image = Properties.Resources.icons8_eliminar_30;
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // FrmTipoIdentificacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1006, 472);
            Controls.Add(lblMensaje);
            Controls.Add(btnExportarExcel);
            Controls.Add(dgvTipoIdentificacion);
            Controls.Add(txtSiglas);
            Controls.Add(label3);
            Controls.Add(txtIdTipoIdentificacion);
            Controls.Add(txtNombreTipoIdentificacion);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmTipoIdentificacion";
            Text = "FrmTipoIdentificacion";
            ((System.ComponentModel.ISupportInitialize)dgvTipoIdentificacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)tipoIdentificacionBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnGuardar;
        private TextBox txtNombreTipoIdentificacion;
        private TextBox txtIdTipoIdentificacion;
        private Label label3;
        private TextBox txtSiglas;
        private DataGridView dgvTipoIdentificacion;
        private BindingSource tipoIdentificacionBindingSource;
        private Button btnExportarExcel;
        private Label lblMensaje;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn TipoIdentificacion;
        private DataGridViewTextBoxColumn Siglas;
        private DataGridViewImageColumn Column1;
    }
}