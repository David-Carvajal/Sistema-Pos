namespace SistemaPOS
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            label1 = new Label();
            label2 = new Label();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            label5 = new Label();
            label6 = new Label();
            btnLogin = new Button();
            label7 = new Label();
            label8 = new Label();
            btnCancelar = new Button();
            label9 = new Label();
            label10 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Teal;
            label1.Dock = DockStyle.Left;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(306, 338);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Teal;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(58, 65);
            label2.Name = "label2";
            label2.Size = new Size(175, 37);
            label2.TabIndex = 1;
            label2.Text = "SurtiExpress";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.Teal;
            txtUsuario.ForeColor = Color.White;
            txtUsuario.Location = new Point(399, 88);
            txtUsuario.Margin = new Padding(3, 2, 3, 2);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(249, 23);
            txtUsuario.TabIndex = 1;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.Teal;
            txtContraseña.ForeColor = Color.White;
            txtContraseña.Location = new Point(399, 147);
            txtContraseña.Margin = new Padding(3, 2, 3, 2);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '⁕';
            txtContraseña.Size = new Size(249, 23);
            txtContraseña.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Teal;
            label5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(102, 112);
            label5.Name = "label5";
            label5.Size = new Size(86, 37);
            label5.TabIndex = 6;
            label5.Text = "de la ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Teal;
            label6.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(116, 162);
            label6.Name = "label6";
            label6.Size = new Size(49, 37);
            label6.TabIndex = 7;
            label6.Text = "83";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Teal;
            btnLogin.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogin.Location = new Point(346, 226);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(146, 31);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label7
            // 
            label7.Location = new Point(0, 256);
            label7.Name = "label7";
            label7.Size = new Size(312, 19);
            label7.TabIndex = 9;
            // 
            // label8
            // 
            label8.Location = new Point(0, 295);
            label8.Name = "label8";
            label8.Size = new Size(312, 19);
            label8.TabIndex = 10;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Teal;
            btnCancelar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(501, 226);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Teal;
            label9.Location = new Point(400, 66);
            label9.Name = "label9";
            label9.Size = new Size(67, 20);
            label9.TabIndex = 12;
            label9.Text = "Usuario:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Teal;
            label10.Location = new Point(399, 126);
            label10.Name = "label10";
            label10.Size = new Size(92, 20);
            label10.TabIndex = 13;
            label10.Text = "Contraseña:";
            // 
            // label3
            // 
            label3.Image = Properties.Resources.icons8_usuario_35__1_;
            label3.Location = new Point(346, 74);
            label3.Name = "label3";
            label3.Size = new Size(47, 40);
            label3.TabIndex = 14;
            // 
            // label4
            // 
            label4.Image = Properties.Resources.icons8_contraseña_35__1_;
            label4.Location = new Point(346, 133);
            label4.Name = "label4";
            label4.Size = new Size(47, 40);
            label4.TabIndex = 15;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(700, 338);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btnCancelar);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(btnLogin);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Label label5;
        private Label label6;
        private Button btnLogin;
        private Label label7;
        private Label label8;
        private Button btnCancelar;
        private Label label9;
        private Label label10;
        private Label label3;
        private Label label4;
    }
}