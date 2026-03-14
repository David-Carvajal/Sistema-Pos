namespace SistemaPOS
{
    partial class FrmFormasPago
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFormasPago));
            label1 = new Label();
            label2 = new Label();
            txtIdFormasPago = new TextBox();
            txtNombreMetodoPago = new TextBox();
            dgvFormasPago = new DataGridView();
            formasPagoBindingSource = new BindingSource(components);
            btnGuardar = new Button();
            btnExportarExcel = new Button();
            lblMensaje = new Label();
            Id = new DataGridViewTextBoxColumn();
            MetodoPago = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)dgvFormasPago).BeginInit();
            ((System.ComponentModel.ISupportInitialize)formasPagoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 34);
            label1.Name = "label1";
            label1.Size = new Size(154, 23);
            label1.TabIndex = 0;
            label1.Text = "Id formas de pago";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(480, 34);
            label2.Name = "label2";
            label2.Size = new Size(185, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombre metodo pago";
            // 
            // txtIdFormasPago
            // 
            txtIdFormasPago.Enabled = false;
            txtIdFormasPago.Location = new Point(206, 33);
            txtIdFormasPago.Name = "txtIdFormasPago";
            txtIdFormasPago.Size = new Size(256, 27);
            txtIdFormasPago.TabIndex = 3;
            // 
            // txtNombreMetodoPago
            // 
            txtNombreMetodoPago.Location = new Point(671, 33);
            txtNombreMetodoPago.Name = "txtNombreMetodoPago";
            txtNombreMetodoPago.Size = new Size(256, 27);
            txtNombreMetodoPago.TabIndex = 4;
            // 
            // dgvFormasPago
            // 
            dgvFormasPago.AutoGenerateColumns = false;
            dgvFormasPago.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFormasPago.Columns.AddRange(new DataGridViewColumn[] { Id, MetodoPago, Column1 });
            dgvFormasPago.DataSource = formasPagoBindingSource;
            dgvFormasPago.Location = new Point(474, 161);
            dgvFormasPago.Name = "dgvFormasPago";
            dgvFormasPago.RowHeadersWidth = 51;
            dgvFormasPago.Size = new Size(453, 188);
            dgvFormasPago.TabIndex = 5;
            dgvFormasPago.CellClick += dgvFormasPago_CellClick;
            // 
            // formasPagoBindingSource
            // 
            formasPagoBindingSource.DataSource = typeof(SistemaPos.Entidades.FormasPago);
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(46, 120);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(115, 35);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(812, 120);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(115, 35);
            btnExportarExcel.TabIndex = 7;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.Location = new Point(475, 133);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(59, 23);
            lblMensaje.TabIndex = 8;
            lblMensaje.Text = "label3";
            lblMensaje.Visible = false;
            // 
            // Id
            // 
            Id.DataPropertyName = "IdFormaPago";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // MetodoPago
            // 
            MetodoPago.DataPropertyName = "NombreMetodoPago";
            MetodoPago.HeaderText = "Metodo Pago";
            MetodoPago.MinimumWidth = 6;
            MetodoPago.Name = "MetodoPago";
            MetodoPago.Width = 150;
            // 
            // Column1
            // 
            Column1.HeaderText = "Eliminar";
            Column1.Image = Properties.Resources.IconoEliminar2_30;
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // FrmFormasPago
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1041, 450);
            Controls.Add(lblMensaje);
            Controls.Add(btnExportarExcel);
            Controls.Add(btnGuardar);
            Controls.Add(dgvFormasPago);
            Controls.Add(txtNombreMetodoPago);
            Controls.Add(txtIdFormasPago);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmFormasPago";
            Text = "FrmFormasPago";
            ((System.ComponentModel.ISupportInitialize)dgvFormasPago).EndInit();
            ((System.ComponentModel.ISupportInitialize)formasPagoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtIdFormasPago;
        private TextBox txtNombreMetodoPago;
        private DataGridView dgvFormasPago;
        private BindingSource formasPagoBindingSource;
        private Button btnGuardar;
        private DataGridViewTextBoxColumn idFormaPagoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nombreMetodoPagoDataGridViewTextBoxColumn;
        private DataGridViewImageColumn Column1;
        private Button btnExportarExcel;
        private Label lblMensaje;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn MetodoPago;
    }
}