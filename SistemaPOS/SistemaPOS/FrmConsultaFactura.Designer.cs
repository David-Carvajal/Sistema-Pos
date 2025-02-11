namespace SistemaPOS
{
    partial class FrmConsultaFactura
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsultaFactura));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblMensaje = new Label();
            txtCliente = new TextBox();
            cbformasPago = new ComboBox();
            cbUsuario = new ComboBox();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            btnExportarExcel = new Button();
            btnBuscar = new Button();
            dgvFacturacionVentas = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            FechaVenta = new DataGridViewTextBoxColumn();
            NumeroFactura = new DataGridViewTextBoxColumn();
            Cliente = new DataGridViewTextBoxColumn();
            ValorVenta = new DataGridViewTextBoxColumn();
            Descuento = new DataGridViewTextBoxColumn();
            VentaTotal = new DataGridViewTextBoxColumn();
            FormasDePago = new DataGridViewTextBoxColumn();
            Cambio = new DataGridViewTextBoxColumn();
            Usuario = new DataGridViewTextBoxColumn();
            facturacionVentasBindingSource = new BindingSource(components);
            btnNuevaFactura = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFacturacionVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)facturacionVentasBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.Location = new Point(29, 24);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 0;
            label1.Text = "Fecha Inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.Location = new Point(468, 24);
            label2.Name = "label2";
            label2.Size = new Size(84, 23);
            label2.TabIndex = 1;
            label2.Text = "Fecha Fin";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.Location = new Point(29, 103);
            label3.Name = "label3";
            label3.Size = new Size(66, 23);
            label3.TabIndex = 2;
            label3.Text = "Cliente";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.Location = new Point(468, 103);
            label4.Name = "label4";
            label4.Size = new Size(131, 23);
            label4.TabIndex = 3;
            label4.Text = "Forma de Pago";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.Location = new Point(29, 195);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 4;
            label5.Text = "Usuario";
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblMensaje.Location = new Point(855, 268);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(59, 23);
            lblMensaje.TabIndex = 5;
            lblMensaje.Text = "label6";
            lblMensaje.Visible = false;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(138, 102);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(256, 27);
            txtCliente.TabIndex = 9;
            // 
            // cbformasPago
            // 
            cbformasPago.FormattingEnabled = true;
            cbformasPago.Location = new Point(605, 102);
            cbformasPago.Name = "cbformasPago";
            cbformasPago.Size = new Size(256, 28);
            cbformasPago.TabIndex = 10;
            // 
            // cbUsuario
            // 
            cbUsuario.FormattingEnabled = true;
            cbUsuario.Location = new Point(138, 194);
            cbUsuario.Name = "cbUsuario";
            cbUsuario.Size = new Size(256, 28);
            cbUsuario.TabIndex = 11;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(138, 24);
            dtpFechaInicio.MinDate = new DateTime(1953, 1, 1, 0, 0, 0, 0);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(256, 30);
            dtpFechaInicio.TabIndex = 12;
            dtpFechaInicio.Value = new DateTime(2024, 8, 1, 12, 18, 29, 0);
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(605, 20);
            dtpFechaFin.MinDate = new DateTime(1953, 1, 1, 0, 0, 0, 0);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(256, 30);
            dtpFechaFin.TabIndex = 13;
            dtpFechaFin.Value = new DateTime(2024, 8, 1, 12, 18, 24, 0);
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(1188, 262);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(115, 35);
            btnExportarExcel.TabIndex = 14;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.White;
            btnBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = SystemColors.ActiveCaptionText;
            btnBuscar.Image = Properties.Resources.icons8_google_web_search_30;
            btnBuscar.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscar.Location = new Point(468, 189);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(115, 35);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "Buscar";
            btnBuscar.TextAlign = ContentAlignment.MiddleRight;
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvFacturacionVentas
            // 
            dgvFacturacionVentas.AutoGenerateColumns = false;
            dgvFacturacionVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturacionVentas.Columns.AddRange(new DataGridViewColumn[] { id, FechaVenta, NumeroFactura, Cliente, ValorVenta, Descuento, VentaTotal, FormasDePago, Cambio, Usuario });
            dgvFacturacionVentas.DataSource = facturacionVentasBindingSource;
            dgvFacturacionVentas.Location = new Point(29, 309);
            dgvFacturacionVentas.Name = "dgvFacturacionVentas";
            dgvFacturacionVentas.RowHeadersWidth = 51;
            dgvFacturacionVentas.Size = new Size(1274, 188);
            dgvFacturacionVentas.TabIndex = 16;
            // 
            // id
            // 
            id.DataPropertyName = "IdEncabezadoVentas";
            id.HeaderText = "Id";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.Width = 80;
            // 
            // FechaVenta
            // 
            FechaVenta.DataPropertyName = "FechaHoraVenta";
            FechaVenta.HeaderText = "Fecha/Hora Venta";
            FechaVenta.MinimumWidth = 6;
            FechaVenta.Name = "FechaVenta";
            FechaVenta.Width = 140;
            // 
            // NumeroFactura
            // 
            NumeroFactura.DataPropertyName = "NumeroFacturacion";
            NumeroFactura.HeaderText = "Numero Fac ";
            NumeroFactura.MinimumWidth = 6;
            NumeroFactura.Name = "NumeroFactura";
            NumeroFactura.Width = 125;
            // 
            // Cliente
            // 
            Cliente.DataPropertyName = "nombreCliente";
            Cliente.HeaderText = "Cliente";
            Cliente.MinimumWidth = 6;
            Cliente.Name = "Cliente";
            Cliente.ReadOnly = true;
            Cliente.Width = 125;
            // 
            // ValorVenta
            // 
            ValorVenta.DataPropertyName = "ValorVenta";
            ValorVenta.HeaderText = "Valor Venta";
            ValorVenta.MinimumWidth = 6;
            ValorVenta.Name = "ValorVenta";
            ValorVenta.Width = 125;
            // 
            // Descuento
            // 
            Descuento.DataPropertyName = "ValorDescuento";
            Descuento.HeaderText = "Descuento";
            Descuento.MinimumWidth = 6;
            Descuento.Name = "Descuento";
            Descuento.Width = 125;
            // 
            // VentaTotal
            // 
            VentaTotal.DataPropertyName = "ValorTotal";
            VentaTotal.HeaderText = "Total";
            VentaTotal.MinimumWidth = 6;
            VentaTotal.Name = "VentaTotal";
            VentaTotal.Width = 125;
            // 
            // FormasDePago
            // 
            FormasDePago.DataPropertyName = "nombreFormapago";
            FormasDePago.HeaderText = "FormasDePago";
            FormasDePago.MinimumWidth = 6;
            FormasDePago.Name = "FormasDePago";
            FormasDePago.ReadOnly = true;
            FormasDePago.Width = 125;
            // 
            // Cambio
            // 
            Cambio.DataPropertyName = "ValorCambio";
            Cambio.HeaderText = "Cambio";
            Cambio.MinimumWidth = 6;
            Cambio.Name = "Cambio";
            Cambio.Width = 125;
            // 
            // Usuario
            // 
            Usuario.DataPropertyName = "nombreUsuario";
            Usuario.HeaderText = "Usuario";
            Usuario.MinimumWidth = 6;
            Usuario.Name = "Usuario";
            Usuario.ReadOnly = true;
            Usuario.Width = 125;
            // 
            // facturacionVentasBindingSource
            // 
            facturacionVentasBindingSource.DataSource = typeof(SistemaPos.Entidades.FacturacionVentas);
            // 
            // btnNuevaFactura
            // 
            btnNuevaFactura.BackColor = Color.White;
            btnNuevaFactura.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaFactura.ForeColor = SystemColors.ActiveCaptionText;
            btnNuevaFactura.Image = Properties.Resources.icons8_facturación_30;
            btnNuevaFactura.ImageAlign = ContentAlignment.MiddleLeft;
            btnNuevaFactura.Location = new Point(29, 262);
            btnNuevaFactura.Name = "btnNuevaFactura";
            btnNuevaFactura.Size = new Size(160, 35);
            btnNuevaFactura.TabIndex = 17;
            btnNuevaFactura.Text = "Nueva Factura";
            btnNuevaFactura.TextAlign = ContentAlignment.MiddleRight;
            btnNuevaFactura.UseVisualStyleBackColor = false;
            btnNuevaFactura.Click += btnNuevaFactura_Click;
            // 
            // FrmConsultaFactura
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1595, 633);
            Controls.Add(btnNuevaFactura);
            Controls.Add(dgvFacturacionVentas);
            Controls.Add(btnBuscar);
            Controls.Add(btnExportarExcel);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(cbUsuario);
            Controls.Add(cbformasPago);
            Controls.Add(txtCliente);
            Controls.Add(lblMensaje);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmConsultaFactura";
            Text = "FrmConsultaFactura";
            ((System.ComponentModel.ISupportInitialize)dgvFacturacionVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)facturacionVentasBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblMensaje;
        private TextBox txtCliente;
        private ComboBox cbformasPago;
        private ComboBox cbUsuario;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Button btnExportarExcel;
        private Button btnBuscar;
        private DataGridView dgvFacturacionVentas;
        private DataGridViewTextBoxColumn idEncabezadoVentasDataGridViewTextBoxColumn;
        private BindingSource facturacionVentasBindingSource;
        private DataGridViewTextBoxColumn formasDePagoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn usuarioDataGridViewTextBoxColumn;
        private Button btnNuevaFactura;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn FechaVenta;
        private DataGridViewTextBoxColumn NumeroFactura;
        private DataGridViewTextBoxColumn Cliente;
        private DataGridViewTextBoxColumn ValorVenta;
        private DataGridViewTextBoxColumn Descuento;
        private DataGridViewTextBoxColumn VentaTotal;
        private DataGridViewTextBoxColumn FormasDePago;
        private DataGridViewTextBoxColumn Cambio;
        private DataGridViewTextBoxColumn Usuario;
    }
}