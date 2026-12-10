namespace CapaPresentacion
{
    partial class FrmAcercaDe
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
            lblIntegrantes = new Label();
            btnCerrar = new Button();
            SuspendLayout();

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Inventario de productos";

            // TODO: poner los nombres reales del grupo
            lblIntegrantes.AutoSize = true;
            lblIntegrantes.Location = new Point(20, 60);
            lblIntegrantes.Name = "lblIntegrantes";
            lblIntegrantes.Text = "Integrantes:\r\n\r\nPersona 1\r\nPersona 2\r\nJuan Daniel\r\nPersona 4";

            btnCerrar.Location = new Point(130, 190);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 30);
            btnCerrar.Text = "Cerrar";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 240);
            Controls.Add(lblTitulo);
            Controls.Add(lblIntegrantes);
            Controls.Add(btnCerrar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAcercaDe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Acerca de";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblIntegrantes;
        private Button btnCerrar;
    }
}
