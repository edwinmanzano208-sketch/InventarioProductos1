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
            lblTitulo = new Label();
            lblUsuario = new Label();
            lblContrasena = new Label();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            btnEntrar = new Button();
            btnCancelar = new Button();
            SuspendLayout();

            // Título
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Inicio de sesión";

            // Etiquetas
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 68);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario:";

            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(20, 108);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Text = "Contraseña:";

            // Cajas de texto
            txtUsuario.Location = new Point(130, 65);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(200, 23);

            // La contraseña no se ve: se muestran puntos en lugar de letras
            txtContrasena.Location = new Point(130, 105);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(200, 23);
            txtContrasena.UseSystemPasswordChar = true;

            // Botones
            btnEntrar.Location = new Point(130, 150);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(95, 32);
            btnEntrar.Text = "Entrar";

            btnCancelar.Location = new Point(235, 150);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 32);
            btnCancelar.Text = "Cancelar";

            // Formulario
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(360, 205);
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
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblContrasena;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnEntrar;
        private Button btnCancelar;
    }
}