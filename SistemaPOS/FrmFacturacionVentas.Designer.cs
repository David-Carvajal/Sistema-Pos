namespace SistemaPOS
{
    partial class FrmFacturacionVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFacturacionVentas));
            label1 = new Label();
            txtCliente = new TextBox();
            btnBuscar = new Button();
            detalleVentasBindingSource1 = new BindingSource(components);
            detalleVentasBindingSource = new BindingSource(components);
            productoBindingSource = new BindingSource(components);
            txtCodigoBarras = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cbFormasPago = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            LblTotalPago = new Label();
            label6 = new Label();
            panel2 = new Panel();
            Lblcambio = new Label();
            label8 = new Label();
            txtEfectivo = new TextBox();
            label10 = new Label();
            detalleVentasBindingSource3 = new BindingSource(components);
            detalleVentasBindingSource2 = new BindingSource(components);
            dgvDetalleVentas = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            CantidadProducto = new DataGridViewTextBoxColumn();
            valorUnitarioDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            valorTotalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Eliminar = new DataGridViewImageColumn();
            btnAñadirProducto = new Button();
            btnGuardar = new Button();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVentas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(62, 20);
            label1.Name = "label1";
            label1.Size = new Size(66, 23);
            label1.TabIndex = 0;
            label1.Text = "Cliente";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(208, 20);
            txtCliente.Name = "txtCliente";
            txtCliente.ReadOnly = true;
            txtCliente.Size = new Size(256, 27);
            txtCliente.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.White;
            btnBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = SystemColors.ActiveCaptionText;
            btnBuscar.Image = Properties.Resources.icons8_google_web_search_30;
            btnBuscar.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscar.Location = new Point(507, 15);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(171, 35);
            btnBuscar.TabIndex = 16;
            btnBuscar.Text = "Buscar";
            btnBuscar.TextAlign = ContentAlignment.MiddleRight;
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // detalleVentasBindingSource1
            // 
            detalleVentasBindingSource1.DataSource = typeof(SistemaPos.Entidades.DetalleVentas);
            // 
            // detalleVentasBindingSource
            // 
            detalleVentasBindingSource.DataSource = typeof(SistemaPos.Entidades.DetalleVentas);
            // 
            // productoBindingSource
            // 
            productoBindingSource.DataSource = typeof(SistemaPos.Entidades.Producto);
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(62, 147);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(402, 27);
            txtCodigoBarras.TabIndex = 1;
            txtCodigoBarras.KeyPress += txtCodigoBarras_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(62, 110);
            label2.Name = "label2";
            label2.Size = new Size(83, 23);
            label2.TabIndex = 19;
            label2.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(62, 54);
            label3.Name = "label3";
            label3.Size = new Size(132, 23);
            label3.TabIndex = 20;
            label3.Text = "Forma de pago";
            // 
            // cbFormasPago
            // 
            cbFormasPago.FormattingEnabled = true;
            cbFormasPago.Location = new Point(208, 53);
            cbFormasPago.Name = "cbFormasPago";
            cbFormasPago.Size = new Size(256, 28);
            cbFormasPago.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(806, 47);
            label4.Name = "label4";
            label4.Size = new Size(120, 23);
            label4.TabIndex = 22;
            label4.Text = "Total a Pagar:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(806, 177);
            label5.Name = "label5";
            label5.Size = new Size(77, 23);
            label5.TabIndex = 23;
            label5.Text = "Cambio:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(LblTotalPago);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(806, 89);
            panel1.Name = "panel1";
            panel1.Size = new Size(418, 85);
            panel1.TabIndex = 24;
            // 
            // LblTotalPago
            // 
            LblTotalPago.AutoSize = true;
            LblTotalPago.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            LblTotalPago.ForeColor = Color.LimeGreen;
            LblTotalPago.Location = new Point(61, 0);
            LblTotalPago.Name = "LblTotalPago";
            LblTotalPago.Size = new Size(70, 81);
            LblTotalPago.TabIndex = 27;
            LblTotalPago.Text = "0";
            LblTotalPago.Click += LblTotalPago_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            label6.ForeColor = Color.LimeGreen;
            label6.Location = new Point(8, 0);
            label6.Name = "label6";
            label6.Size = new Size(70, 81);
            label6.TabIndex = 26;
            label6.Text = "$";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(Lblcambio);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(806, 223);
            panel2.Name = "panel2";
            panel2.Size = new Size(418, 85);
            panel2.TabIndex = 25;
            // 
            // Lblcambio
            // 
            Lblcambio.AutoSize = true;
            Lblcambio.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            Lblcambio.ForeColor = Color.Red;
            Lblcambio.Location = new Point(61, 0);
            Lblcambio.Name = "Lblcambio";
            Lblcambio.Size = new Size(70, 81);
            Lblcambio.TabIndex = 27;
            Lblcambio.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            label8.ForeColor = Color.Red;
            label8.Location = new Point(8, 0);
            label8.Name = "label8";
            label8.Size = new Size(70, 81);
            label8.TabIndex = 26;
            label8.Text = "$";
            // 
            // txtEfectivo
            // 
            txtEfectivo.Location = new Point(806, 395);
            txtEfectivo.Name = "txtEfectivo";
            txtEfectivo.Size = new Size(321, 27);
            txtEfectivo.TabIndex = 26;
            txtEfectivo.TextChanged += txtEfectivo_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(806, 353);
            label10.Name = "label10";
            label10.Size = new Size(79, 23);
            label10.TabIndex = 27;
            label10.Text = "Efectivo:";
            // 
            // detalleVentasBindingSource3
            // 
            detalleVentasBindingSource3.DataSource = typeof(SistemaPos.Entidades.DetalleVentas);
            // 
            // detalleVentasBindingSource2
            // 
            detalleVentasBindingSource2.DataSource = typeof(SistemaPos.Entidades.DetalleVentas);
            // 
            // dgvDetalleVentas
            // 
            dgvDetalleVentas.AutoGenerateColumns = false;
            dgvDetalleVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVentas.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, CantidadProducto, valorUnitarioDataGridViewTextBoxColumn, valorTotalDataGridViewTextBoxColumn, Eliminar });
            dgvDetalleVentas.DataSource = detalleVentasBindingSource2;
            dgvDetalleVentas.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvDetalleVentas.Location = new Point(62, 234);
            dgvDetalleVentas.Name = "dgvDetalleVentas";
            dgvDetalleVentas.RowHeadersWidth = 51;
            dgvDetalleVentas.Size = new Size(678, 188);
            dgvDetalleVentas.TabIndex = 28;
            dgvDetalleVentas.CellClick += dgvDetalleVentas_CellClick;
            dgvDetalleVentas.CellEndEdit += dgvDetalleVentas_CellEndEdit;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "NombreProducto";
            dataGridViewTextBoxColumn1.HeaderText = "Producto";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // CantidadProducto
            // 
            CantidadProducto.DataPropertyName = "CantidadProducto";
            CantidadProducto.HeaderText = "Cantidad Producto";
            CantidadProducto.MinimumWidth = 6;
            CantidadProducto.Name = "CantidadProducto";
            CantidadProducto.Width = 125;
            // 
            // valorUnitarioDataGridViewTextBoxColumn
            // 
            valorUnitarioDataGridViewTextBoxColumn.DataPropertyName = "ValorUnitario";
            valorUnitarioDataGridViewTextBoxColumn.HeaderText = "ValorUnitario";
            valorUnitarioDataGridViewTextBoxColumn.MinimumWidth = 6;
            valorUnitarioDataGridViewTextBoxColumn.Name = "valorUnitarioDataGridViewTextBoxColumn";
            valorUnitarioDataGridViewTextBoxColumn.Width = 125;
            // 
            // valorTotalDataGridViewTextBoxColumn
            // 
            valorTotalDataGridViewTextBoxColumn.DataPropertyName = "ValorTotal";
            valorTotalDataGridViewTextBoxColumn.HeaderText = "ValorTotal";
            valorTotalDataGridViewTextBoxColumn.MinimumWidth = 6;
            valorTotalDataGridViewTextBoxColumn.Name = "valorTotalDataGridViewTextBoxColumn";
            valorTotalDataGridViewTextBoxColumn.Width = 125;
            // 
            // Eliminar
            // 
            Eliminar.HeaderText = "Eliminar";
            Eliminar.Image = Properties.Resources.icons8_eliminar_30;
            Eliminar.MinimumWidth = 6;
            Eliminar.Name = "Eliminar";
            Eliminar.Width = 125;
            // 
            // btnAñadirProducto
            // 
            btnAñadirProducto.BackColor = Color.White;
            btnAñadirProducto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAñadirProducto.ForeColor = SystemColors.ActiveCaptionText;
            btnAñadirProducto.Image = Properties.Resources.icons8_agregar_a_carrito_de_compras_30;
            btnAñadirProducto.ImageAlign = ContentAlignment.MiddleLeft;
            btnAñadirProducto.Location = new Point(62, 188);
            btnAñadirProducto.Name = "btnAñadirProducto";
            btnAñadirProducto.Size = new Size(193, 40);
            btnAñadirProducto.TabIndex = 4;
            btnAñadirProducto.Text = "Añadir Producto";
            btnAñadirProducto.TextAlign = ContentAlignment.MiddleRight;
            btnAñadirProducto.UseVisualStyleBackColor = false;
            btnAñadirProducto.Click += btnAñadirProducto_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(507, 139);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(171, 40);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar Factura";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmFacturacionVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1327, 584);
            Controls.Add(btnGuardar);
            Controls.Add(btnAñadirProducto);
            Controls.Add(dgvDetalleVentas);
            Controls.Add(label10);
            Controls.Add(txtEfectivo);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbFormasPago);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtCodigoBarras);
            Controls.Add(btnBuscar);
            Controls.Add(txtCliente);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmFacturacionVentas";
            Text = "FrmFacturacionVentas";
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource3).EndInit();
            ((System.ComponentModel.ISupportInitialize)detalleVentasBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCliente;
        private Button btnBuscar;
        private BindingSource productoBindingSource;
        private BindingSource detalleVentasBindingSource;
        private TextBox txtCodigoBarras;
        private BindingSource detalleVentasBindingSource1;
        private Label label2;
        private Label label3;
        private ComboBox cbFormasPago;
        private Label label4;
        private Label label5;
        private Panel panel1;
        private Label LblTotalPago;
        private Label label6;
        private Panel panel2;
        private Label Lblcambio;
        private Label label8;
        private TextBox txtEfectivo;
        private Label label10;
        private BindingSource detalleVentasBindingSource2;
        private BindingSource detalleVentasBindingSource3;
        private DataGridViewTextBoxColumn productoDataGridViewTextBoxColumn;
        private DataGridView dgvDetalleVentas;
        private Button btnAñadirProducto;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn CantidadProducto;
        private DataGridViewTextBoxColumn valorUnitarioDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn valorTotalDataGridViewTextBoxColumn;
        private DataGridViewImageColumn Eliminar;
        private Button btnGuardar;
    }
}