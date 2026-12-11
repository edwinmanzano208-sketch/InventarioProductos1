namespace CapaPresentacion
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picLogo = new PictureBox();
            lblTitulo = new Label();
            lblUsuario = new Label();
            lblContrasena = new Label();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            btnEntrar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();

            // Logo (la imagen se carga desde el código, en FrmLogin.cs)
            picLogo.Location = new Point(110, 10);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(140, 90);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;

            // Título
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 110);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Inicio de sesión";

            // Etiquetas
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 163);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario:";

            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(20, 203);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Text = "Contraseña:";

            // Cajas de texto
            txtUsuario.Location = new Point(130, 160);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(200, 23);

            // La contraseña no se ve: se muestran puntos en lugar de letras
            txtContrasena.Location = new Point(130, 200);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(200, 23);
            txtContrasena.UseSystemPasswordChar = true;

            // Botones
            btnEntrar.Location = new Point(130, 245);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(95, 32);
            btnEntrar.Text = "Entrar";

            btnCancelar.Location = new Point(235, 245);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 32);
            btnCancelar.Text = "Cancelar";

            // Formulario
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(360, 295);
            Controls.Add(picLogo);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(lblContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(txtContrasena);
            Controls.Add(btnEntrar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox picLogo;
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblContrasena;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnEntrar;
        private Button btnCancelar;
    }
}