namespace SistemaPOS
{
    partial class FrmProducto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProducto));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtIdProducto = new TextBox();
            txtCodigoBarras = new TextBox();
            btnGuardar = new Button();
            dgvProducto = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            NombreProducto = new DataGridViewTextBoxColumn();
            CodigodeBarras = new DataGridViewTextBoxColumn();
            PrecioProducto = new DataGridViewTextBoxColumn();
            CantidadDisponible = new DataGridViewTextBoxColumn();
            IvaProducto = new DataGridViewTextBoxColumn();
            PorcentajeGanancia = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewImageColumn();
            productoBindingSource = new BindingSource(components);
            label7 = new Label();
            txtNombreProducto = new TextBox();
            nudCantidadDisponible = new NumericUpDown();
            nudIvaProducto = new NumericUpDown();
            nudPorcentajeGanancia = new NumericUpDown();
            nudPrecioProducto = new NumericUpDown();
            btnExportarExcel = new Button();
            grbMantenimientosProductos = new GroupBox();
            grbFiltros = new GroupBox();
            btnBuscarF = new Button();
            txtNombreFiltro = new TextBox();
            label9 = new Label();
            txtCodigoBarrasFiltro = new TextBox();
            label8 = new Label();
            lblMensaje = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadDisponible).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIvaProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPorcentajeGanancia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioProducto).BeginInit();
            grbMantenimientosProductos.SuspendLayout();
            grbFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 67);
            label1.Name = "label1";
            label1.Size = new Size(102, 23);
            label1.TabIndex = 0;
            label1.Text = "Id Producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(1358, 64);
            label2.Name = "label2";
            label2.Size = new Size(151, 23);
            label2.TabIndex = 1;
            label2.Text = "Codigo de barras ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 149);
            label3.Name = "label3";
            label3.Size = new Size(137, 23);
            label3.TabIndex = 2;
            label3.Text = "Precio Producto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(721, 140);
            label4.Name = "label4";
            label4.Size = new Size(171, 23);
            label4.TabIndex = 3;
            label4.Text = "Cantidad Disponible";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(1358, 149);
            label5.Name = "label5";
            label5.Size = new Size(111, 23);
            label5.TabIndex = 4;
            label5.Text = "Iva Producto";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(9, 233);
            label6.Name = "label6";
            label6.Size = new Size(105, 23);
            label6.TabIndex = 5;
            label6.Text = "% Ganancia";
            // 
            // txtIdProducto
            // 
            txtIdProducto.BackColor = Color.Teal;
            txtIdProducto.Enabled = false;
            txtIdProducto.ForeColor = Color.White;
            txtIdProducto.Location = new Point(187, 64);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(254, 30);
            txtIdProducto.TabIndex = 1;
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.BackColor = Color.Teal;
            txtCodigoBarras.ForeColor = Color.White;
            txtCodigoBarras.Location = new Point(1514, 63);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(254, 30);
            txtCodigoBarras.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGuardar.Image = Properties.Resources.IconoGuardarPng_30;
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(721, 223);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(115, 45);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvProducto
            // 
            dgvProducto.AutoGenerateColumns = false;
            dgvProducto.BackgroundColor = Color.Teal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkCyan;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.PaleTurquoise;
            dataGridViewCellStyle1.SelectionForeColor = Color.LightSeaGreen;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducto.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducto.Columns.AddRange(new DataGridViewColumn[] { Id, NombreProducto, CodigodeBarras, PrecioProducto, CantidadDisponible, IvaProducto, PorcentajeGanancia, Column1 });
            dgvProducto.DataSource = productoBindingSource;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Teal;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = Color.PaleTurquoise;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducto.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProducto.GridColor = Color.Aquamarine;
            dgvProducto.Location = new Point(773, 680);
            dgvProducto.Name = "dgvProducto";
            dgvProducto.RowHeadersWidth = 51;
            dgvProducto.Size = new Size(1065, 188);
            dgvProducto.TabIndex = 13;
            dgvProducto.CellClick += dgvProducto_CellClick;
            dgvProducto.RowPrePaint += dgvProducto_RowPrePaint;
            // 
            // Id
            // 
            Id.DataPropertyName = "IdProducto";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // NombreProducto
            // 
            NombreProducto.DataPropertyName = "NombreProducto";
            NombreProducto.HeaderText = "Nombre Producto";
            NombreProducto.MinimumWidth = 6;
            NombreProducto.Name = "NombreProducto";
            NombreProducto.Width = 135;
            // 
            // CodigodeBarras
            // 
            CodigodeBarras.DataPropertyName = "CodigoBarrasProducto";
            CodigodeBarras.HeaderText = "Codigo de barras";
            CodigodeBarras.MinimumWidth = 6;
            CodigodeBarras.Name = "CodigodeBarras";
            CodigodeBarras.Width = 125;
            // 
            // PrecioProducto
            // 
            PrecioProducto.DataPropertyName = "PrecioProducto";
            PrecioProducto.HeaderText = "Precio";
            PrecioProducto.MinimumWidth = 6;
            PrecioProducto.Name = "PrecioProducto";
            PrecioProducto.Width = 125;
            // 
            // CantidadDisponible
            // 
            CantidadDisponible.DataPropertyName = "CantidadDisponibleProducto";
            CantidadDisponible.HeaderText = "Cantidad Disponible";
            CantidadDisponible.MinimumWidth = 6;
            CantidadDisponible.Name = "CantidadDisponible";
            CantidadDisponible.Width = 125;
            // 
            // IvaProducto
            // 
            IvaProducto.DataPropertyName = "IvaProducto";
            IvaProducto.HeaderText = "IvaProducto";
            IvaProducto.MinimumWidth = 6;
            IvaProducto.Name = "IvaProducto";
            IvaProducto.Width = 125;
            // 
            // PorcentajeGanancia
            // 
            PorcentajeGanancia.DataPropertyName = "PorcentajeGanancia";
            PorcentajeGanancia.HeaderText = "%Ganancia";
            PorcentajeGanancia.MinimumWidth = 6;
            PorcentajeGanancia.Name = "PorcentajeGanancia";
            PorcentajeGanancia.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Eliminar";
            Column1.Image = Properties.Resources.IconoEliminar2_30;
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // productoBindingSource
            // 
            productoBindingSource.DataSource = typeof(SistemaPos.Entidades.Producto);
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(721, 56);
            label7.Name = "label7";
            label7.Size = new Size(152, 23);
            label7.TabIndex = 14;
            label7.Text = "Nombre Producto";
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.BackColor = Color.Teal;
            txtNombreProducto.ForeColor = Color.White;
            txtNombreProducto.Location = new Point(898, 56);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(252, 30);
            txtNombreProducto.TabIndex = 2;
            // 
            // nudCantidadDisponible
            // 
            nudCantidadDisponible.BackColor = Color.Teal;
            nudCantidadDisponible.ForeColor = Color.White;
            nudCantidadDisponible.Location = new Point(898, 140);
            nudCantidadDisponible.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudCantidadDisponible.Name = "nudCantidadDisponible";
            nudCantidadDisponible.Size = new Size(251, 30);
            nudCantidadDisponible.TabIndex = 5;
            // 
            // nudIvaProducto
            // 
            nudIvaProducto.BackColor = Color.Teal;
            nudIvaProducto.ForeColor = Color.White;
            nudIvaProducto.Location = new Point(1514, 149);
            nudIvaProducto.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudIvaProducto.Name = "nudIvaProducto";
            nudIvaProducto.Size = new Size(254, 30);
            nudIvaProducto.TabIndex = 6;
            // 
            // nudPorcentajeGanancia
            // 
            nudPorcentajeGanancia.BackColor = Color.Teal;
            nudPorcentajeGanancia.ForeColor = Color.White;
            nudPorcentajeGanancia.Location = new Point(189, 233);
            nudPorcentajeGanancia.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudPorcentajeGanancia.Name = "nudPorcentajeGanancia";
            nudPorcentajeGanancia.Size = new Size(251, 30);
            nudPorcentajeGanancia.TabIndex = 7;
            // 
            // nudPrecioProducto
            // 
            nudPrecioProducto.BackColor = Color.Teal;
            nudPrecioProducto.ForeColor = Color.White;
            nudPrecioProducto.Location = new Point(187, 149);
            nudPrecioProducto.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudPrecioProducto.Name = "nudPrecioProducto";
            nudPrecioProducto.Size = new Size(254, 30);
            nudPrecioProducto.TabIndex = 4;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Image = Properties.Resources.icons8_microsoft_excel_2019_30;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.Location = new Point(1722, 640);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(115, 35);
            btnExportarExcel.TabIndex = 20;
            btnExportarExcel.Text = "Exportar";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // grbMantenimientosProductos
            // 
            grbMantenimientosProductos.Controls.Add(btnGuardar);
            grbMantenimientosProductos.Controls.Add(label1);
            grbMantenimientosProductos.Controls.Add(nudPrecioProducto);
            grbMantenimientosProductos.Controls.Add(label2);
            grbMantenimientosProductos.Controls.Add(nudPorcentajeGanancia);
            grbMantenimientosProductos.Controls.Add(label3);
            grbMantenimientosProductos.Controls.Add(nudIvaProducto);
            grbMantenimientosProductos.Controls.Add(label4);
            grbMantenimientosProductos.Controls.Add(nudCantidadDisponible);
            grbMantenimientosProductos.Controls.Add(label5);
            grbMantenimientosProductos.Controls.Add(txtNombreProducto);
            grbMantenimientosProductos.Controls.Add(label6);
            grbMantenimientosProductos.Controls.Add(label7);
            grbMantenimientosProductos.Controls.Add(txtIdProducto);
            grbMantenimientosProductos.Controls.Add(txtCodigoBarras);
            grbMantenimientosProductos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbMantenimientosProductos.ForeColor = Color.Teal;
            grbMantenimientosProductos.Location = new Point(42, 80);
            grbMantenimientosProductos.Name = "grbMantenimientosProductos";
            grbMantenimientosProductos.Size = new Size(2056, 303);
            grbMantenimientosProductos.TabIndex = 21;
            grbMantenimientosProductos.TabStop = false;
            grbMantenimientosProductos.Text = "Mantenimiento Producto";
            // 
            // grbFiltros
            // 
            grbFiltros.Controls.Add(btnBuscarF);
            grbFiltros.Controls.Add(txtNombreFiltro);
            grbFiltros.Controls.Add(label9);
            grbFiltros.Controls.Add(txtCodigoBarrasFiltro);
            grbFiltros.Controls.Add(label8);
            grbFiltros.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbFiltros.ForeColor = Color.Teal;
            grbFiltros.Location = new Point(42, 459);
            grbFiltros.Name = "grbFiltros";
            grbFiltros.Size = new Size(2056, 125);
            grbFiltros.TabIndex = 22;
            grbFiltros.TabStop = false;
            grbFiltros.Text = "Filtros";
            // 
            // btnBuscarF
            // 
            btnBuscarF.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBuscarF.Image = Properties.Resources.icons8_google_web_search_30;
            btnBuscarF.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarF.Location = new Point(1373, 25);
            btnBuscarF.Name = "btnBuscarF";
            btnBuscarF.Size = new Size(115, 48);
            btnBuscarF.TabIndex = 11;
            btnBuscarF.Text = "Buscar";
            btnBuscarF.TextAlign = ContentAlignment.MiddleRight;
            btnBuscarF.UseVisualStyleBackColor = true;
            // 
            // txtNombreFiltro
            // 
            txtNombreFiltro.BackColor = Color.Teal;
            txtNombreFiltro.ForeColor = Color.White;
            txtNombreFiltro.Location = new Point(898, 39);
            txtNombreFiltro.Name = "txtNombreFiltro";
            txtNombreFiltro.Size = new Size(252, 30);
            txtNombreFiltro.TabIndex = 10;
            txtNombreFiltro.TextChanged += txtNombreFiltro_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.Location = new Point(721, 51);
            label9.Name = "label9";
            label9.Size = new Size(152, 23);
            label9.TabIndex = 15;
            label9.Text = "Nombre Producto";
            // 
            // txtCodigoBarrasFiltro
            // 
            txtCodigoBarrasFiltro.BackColor = Color.Teal;
            txtCodigoBarrasFiltro.ForeColor = Color.White;
            txtCodigoBarrasFiltro.Location = new Point(189, 51);
            txtCodigoBarrasFiltro.Name = "txtCodigoBarrasFiltro";
            txtCodigoBarrasFiltro.Size = new Size(253, 30);
            txtCodigoBarrasFiltro.TabIndex = 9;
            txtCodigoBarrasFiltro.TextChanged += txtCodigoBarrasFiltro_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(9, 55);
            label8.Name = "label8";
            label8.Size = new Size(151, 23);
            label8.TabIndex = 2;
            label8.Text = "Codigo de barras ";
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI Black", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.Location = new Point(1359, 647);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(69, 23);
            lblMensaje.TabIndex = 23;
            lblMensaje.Text = "label10";
            lblMensaje.Visible = false;
            // 
            // FrmProducto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2152, 1308);
            Controls.Add(lblMensaje);
            Controls.Add(grbFiltros);
            Controls.Add(grbMantenimientosProductos);
            Controls.Add(btnExportarExcel);
            Controls.Add(dgvProducto);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmProducto";
            Text = "FrmProducto";
            ((System.ComponentModel.ISupportInitialize)dgvProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)productoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadDisponible).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIvaProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPorcentajeGanancia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioProducto).EndInit();
            grbMantenimientosProductos.ResumeLayout(false);
            grbMantenimientosProductos.PerformLayout();
            grbFiltros.ResumeLayout(false);
            grbFiltros.PerformLayout();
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
        private TextBox txtIdProducto;
        private TextBox txtCodigoBarras;
        private Button btnGuardar;
        private DataGridView dgvProducto;
        private BindingSource productoBindingSource;
        private Label label7;
        private TextBox txtNombreProducto;
        private DataGridViewTextBoxColumn idProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nombreProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn codigoBarrasProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn precioProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cantidadDisponibleProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ivaProductoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn porcentajeGananciaDataGridViewTextBoxColumn;
        private NumericUpDown nudCantidadDisponible;
        private NumericUpDown nudIvaProducto;
        private NumericUpDown nudPorcentajeGanancia;
        private NumericUpDown nudPrecioProducto;
        private Button btnExportarExcel;
        private GroupBox grbMantenimientosProductos;
        private GroupBox grbFiltros;
        private Button btnBuscarF;
        private TextBox textBox2;
        private Label label9;
        private TextBox textBox1;
        private Label label8;
        private Label lblMensaje;
        private DataGridViewTextBoxColumn Ganancia;
        private TextBox txtNombreFiltro;
        private TextBox txtCodigoBarrasFiltro;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NombreProducto;
        private DataGridViewTextBoxColumn CodigodeBarras;
        private DataGridViewTextBoxColumn PrecioProducto;
        private DataGridViewTextBoxColumn CantidadDisponible;
        private DataGridViewTextBoxColumn IvaProducto;
        private DataGridViewTextBoxColumn PorcentajeGanancia;
        private DataGridViewImageColumn Column1;
    }
}