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
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.Location = new Point(23, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(239, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Inventario de productos";
            // 
            // lblIntegrantes
            // 
            lblIntegrantes.AutoSize = true;
            lblIntegrantes.Location = new Point(23, 80);
            lblIntegrantes.Name = "lblIntegrantes";
            lblIntegrantes.Size = new Size(130, 180);
            lblIntegrantes.TabIndex = 1;
            lblIntegrantes.Text = "Integrantes:\r\n\r\nEdwin Manzano\r\n\r\nMaiquelys Areche \r\n\r\nJuan Daniel\r\n\r\n Abel Etius";
            lblIntegrantes.Click += lblIntegrantes_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(149, 253);
            btnCerrar.Margin = new Padding(3, 4, 3, 4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(86, 40);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            // 
            // FrmAcercaDe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 320);
            Controls.Add(lblTitulo);
            Controls.Add(lblIntegrantes);
            Controls.Add(btnCerrar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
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
