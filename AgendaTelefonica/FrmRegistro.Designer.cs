namespace AgendaTelefonica
{
    partial class FrmRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            this.lblCrearcuenta = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblUsuarioR = new System.Windows.Forms.Label();
            this.lblContraseñaR = new System.Windows.Forms.Label();
            this.txtNombreR = new System.Windows.Forms.TextBox();
            this.txtUsuarioR = new System.Windows.Forms.TextBox();
            this.txtContraseñaR = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lblConfirmarcontraseña = new System.Windows.Forms.Label();
            this.txtConfirmarcontraseña = new System.Windows.Forms.TextBox();
            this.linkIniciosesion = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCrearcuenta
            // 
            this.lblCrearcuenta.AutoSize = true;
            this.lblCrearcuenta.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrearcuenta.ForeColor = System.Drawing.Color.Black;
            this.lblCrearcuenta.Location = new System.Drawing.Point(143, 296);
            this.lblCrearcuenta.Name = "lblCrearcuenta";
            this.lblCrearcuenta.Size = new System.Drawing.Size(214, 25);
            this.lblCrearcuenta.TabIndex = 0;
            this.lblCrearcuenta.Text = "REGISTRO DE USUARIO";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.Color.Black;
            this.lblNombre.Location = new System.Drawing.Point(94, 377);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(61, 17);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblUsuarioR
            // 
            this.lblUsuarioR.AutoSize = true;
            this.lblUsuarioR.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioR.ForeColor = System.Drawing.Color.Black;
            this.lblUsuarioR.Location = new System.Drawing.Point(94, 439);
            this.lblUsuarioR.Name = "lblUsuarioR";
            this.lblUsuarioR.Size = new System.Drawing.Size(57, 17);
            this.lblUsuarioR.TabIndex = 2;
            this.lblUsuarioR.Text = "Usuario:";
            // 
            // lblContraseñaR
            // 
            this.lblContraseñaR.AutoSize = true;
            this.lblContraseñaR.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseñaR.ForeColor = System.Drawing.Color.Black;
            this.lblContraseñaR.Location = new System.Drawing.Point(94, 499);
            this.lblContraseñaR.Name = "lblContraseñaR";
            this.lblContraseñaR.Size = new System.Drawing.Size(80, 17);
            this.lblContraseñaR.TabIndex = 3;
            this.lblContraseñaR.Text = "Contraseña:";
            // 
            // txtNombreR
            // 
            this.txtNombreR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombreR.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreR.Location = new System.Drawing.Point(97, 397);
            this.txtNombreR.MaxLength = 50;
            this.txtNombreR.Name = "txtNombreR";
            this.txtNombreR.Size = new System.Drawing.Size(307, 25);
            this.txtNombreR.TabIndex = 4;
            // 
            // txtUsuarioR
            // 
            this.txtUsuarioR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuarioR.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuarioR.Location = new System.Drawing.Point(97, 459);
            this.txtUsuarioR.MaxLength = 50;
            this.txtUsuarioR.Name = "txtUsuarioR";
            this.txtUsuarioR.Size = new System.Drawing.Size(307, 25);
            this.txtUsuarioR.TabIndex = 5;
            // 
            // txtContraseñaR
            // 
            this.txtContraseñaR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContraseñaR.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContraseñaR.Location = new System.Drawing.Point(97, 519);
            this.txtContraseñaR.MaxLength = 100;
            this.txtContraseñaR.Name = "txtContraseñaR";
            this.txtContraseñaR.Size = new System.Drawing.Size(307, 25);
            this.txtContraseñaR.TabIndex = 6;
            this.txtContraseñaR.UseSystemPasswordChar = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(53)))), ((int)(((byte)(84)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Cambria", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(172, 622);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(151, 44);
            this.btnRegistrar.TabIndex = 7;
            this.btnRegistrar.Text = "REGISTRAR";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // lblConfirmarcontraseña
            // 
            this.lblConfirmarcontraseña.AutoSize = true;
            this.lblConfirmarcontraseña.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmarcontraseña.ForeColor = System.Drawing.Color.Black;
            this.lblConfirmarcontraseña.Location = new System.Drawing.Point(94, 557);
            this.lblConfirmarcontraseña.Name = "lblConfirmarcontraseña";
            this.lblConfirmarcontraseña.Size = new System.Drawing.Size(142, 17);
            this.lblConfirmarcontraseña.TabIndex = 8;
            this.lblConfirmarcontraseña.Text = "Confirmar contraseña:";
            // 
            // txtConfirmarcontraseña
            // 
            this.txtConfirmarcontraseña.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmarcontraseña.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmarcontraseña.Location = new System.Drawing.Point(97, 577);
            this.txtConfirmarcontraseña.MaxLength = 100;
            this.txtConfirmarcontraseña.Name = "txtConfirmarcontraseña";
            this.txtConfirmarcontraseña.Size = new System.Drawing.Size(307, 25);
            this.txtConfirmarcontraseña.TabIndex = 9;
            this.txtConfirmarcontraseña.UseSystemPasswordChar = true;
            // 
            // linkIniciosesion
            // 
            this.linkIniciosesion.AutoSize = true;
            this.linkIniciosesion.BackColor = System.Drawing.Color.Transparent;
            this.linkIniciosesion.LinkColor = System.Drawing.Color.DarkSlateBlue;
            this.linkIniciosesion.Location = new System.Drawing.Point(135, 678);
            this.linkIniciosesion.Name = "linkIniciosesion";
            this.linkIniciosesion.Size = new System.Drawing.Size(222, 16);
            this.linkIniciosesion.TabIndex = 10;
            this.linkIniciosesion.TabStop = true;
            this.linkIniciosesion.Text = "¿Ya tienes una cuenta? Inicia sesión";
            this.linkIniciosesion.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkIniciosesion_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(189, 321);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Ingrese sus datos";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-14, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(528, 272);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // FrmRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(170)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(499, 713);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblConfirmarcontraseña);
            this.Controls.Add(this.lblContraseñaR);
            this.Controls.Add(this.lblUsuarioR);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNombreR);
            this.Controls.Add(this.lblCrearcuenta);
            this.Controls.Add(this.txtUsuarioR);
            this.Controls.Add(this.linkIniciosesion);
            this.Controls.Add(this.txtContraseñaR);
            this.Controls.Add(this.txtConfirmarcontraseña);
            this.Controls.Add(this.btnRegistrar);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRegistro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmRegistro";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCrearcuenta;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblUsuarioR;
        private System.Windows.Forms.Label lblContraseñaR;
        private System.Windows.Forms.TextBox txtNombreR;
        private System.Windows.Forms.TextBox txtUsuarioR;
        private System.Windows.Forms.TextBox txtContraseñaR;
        private System.Windows.Forms.Label lblConfirmarcontraseña;
        private System.Windows.Forms.TextBox txtConfirmarcontraseña;
        private System.Windows.Forms.LinkLabel linkIniciosesion;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}