namespace CapaPresentacion
{
    partial class FrmCategoria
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            SuspendLayout();

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 23);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";

            txtNombre.Location = new Point(90, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 23);

            btnNuevo.Location = new Point(20, 70);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(80, 30);
            btnNuevo.Text = "Nuevo";

            btnGuardar.Location = new Point(110, 70);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(80, 30);
            btnGuardar.Text = "Guardar";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 120);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCategoria";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Categoría";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnNuevo;
        private Button btnGuardar;
    }
}
