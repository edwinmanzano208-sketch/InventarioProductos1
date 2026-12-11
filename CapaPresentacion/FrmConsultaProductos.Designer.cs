namespace CapaPresentacion
{
    partial class FrmConsultaProductos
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
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnStockBajo = new Button();
            btnMostrarTodos = new Button();
            lblAviso = new Label();
            dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(23, 9);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(67, 20);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Nombre:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(23, 31);
            txtBuscar.Margin = new Padding(3, 4, 3, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(285, 27);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(314, 31);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(86, 34);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            // 
            // btnStockBajo
            // 
            btnStockBajo.Location = new Point(23, 79);
            btnStockBajo.Margin = new Padding(3, 4, 3, 4);
            btnStockBajo.Name = "btnStockBajo";
            btnStockBajo.Size = new Size(285, 27);
            btnStockBajo.TabIndex = 3;
            btnStockBajo.Text = "Stock bajo (menos de 5)";
            // 
            // btnMostrarTodos
            // 
            btnMostrarTodos.Location = new Point(406, 31);
            btnMostrarTodos.Margin = new Padding(3, 4, 3, 4);
            btnMostrarTodos.Name = "btnMostrarTodos";
            btnMostrarTodos.Size = new Size(126, 34);
            btnMostrarTodos.TabIndex = 4;
            btnMostrarTodos.Text = "Mostrar todos";
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAviso.ForeColor = Color.Red;
            lblAviso.Location = new Point(23, 80);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(0, 23);
            lblAviso.TabIndex = 5;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeight = 29;
            dgvProductos.Location = new Point(23, 120);
            dgvProductos.Margin = new Padding(3, 4, 3, 4);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(983, 507);
            dgvProductos.TabIndex = 6;
            // 
            // FrmConsultaProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 653);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(btnStockBajo);
            Controls.Add(btnMostrarTodos);
            Controls.Add(lblAviso);
            Controls.Add(dgvProductos);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmConsultaProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Consulta de productos";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnStockBajo;
        private Button btnMostrarTodos;
        private Label lblAviso;
        private DataGridView dgvProductos;
    }
}