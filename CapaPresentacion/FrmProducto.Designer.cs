using System;
namespace CapaPresentacion
{
    partial class FrmProducto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProducto));
            lblCodigo = new Label();
            lblNombre = new Label();
            lblPrecio = new Label();
            lblStock = new Label();
            lblCategoria = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            cboCategoria = new ComboBox();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnStockBajo = new Button();
            btnMostrarTodos = new Button();
            dgvProductos = new DataGridView();
            lblValorTotal = new Label();
            btnHabilitar = new Button();
            menuStrip1 = new MenuStrip();
            mnuEntrada = new ToolStripMenuItem();
            mnuCategoria = new ToolStripMenuItem();
            mnuConsulta = new ToolStripMenuItem();
            mnuConsultaProductos = new ToolStripMenuItem();
            mnuConsultaCategorias = new ToolStripMenuItem();
            mnuSistema = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            btnCategorias = new Button();
            btnAcercaDe = new Button();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(23, 63);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(61, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 109);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(23, 156);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(53, 20);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(23, 203);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(48, 20);
            lblStock.TabIndex = 3;
            lblStock.Text = "Stock:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(23, 249);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(77, 20);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(114, 59);
            txtCodigo.Margin = new Padding(3, 4, 3, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(228, 27);
            txtCodigo.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(114, 105);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(228, 27);
            txtNombre.TabIndex = 6;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(114, 152);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(228, 27);
            txtPrecio.TabIndex = 7;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(114, 199);
            txtStock.Margin = new Padding(3, 4, 3, 4);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(228, 27);
            txtStock.TabIndex = 8;
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(114, 245);
            cboCategoria.Margin = new Padding(3, 4, 3, 4);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(228, 28);
            cboCategoria.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(23, 299);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(80, 40);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(114, 299);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(95, 40);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(229, 299);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(80, 40);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(337, 299);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(80, 40);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(457, 59);
            txtBuscar.Margin = new Padding(3, 4, 3, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(228, 27);
            txtBuscar.TabIndex = 14;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(697, 56);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(86, 36);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "Buscar";
            // 
            // btnStockBajo
            // 
            btnStockBajo.Location = new Point(457, 112);
            btnStockBajo.Margin = new Padding(3, 4, 3, 4);
            btnStockBajo.Name = "btnStockBajo";
            btnStockBajo.Size = new Size(217, 40);
            btnStockBajo.TabIndex = 16;
            btnStockBajo.Text = "Stock bajo (menos de 5)";
            // 
            // btnMostrarTodos
            // 
            btnMostrarTodos.Location = new Point(686, 112);
            btnMostrarTodos.Margin = new Padding(3, 4, 3, 4);
            btnMostrarTodos.Name = "btnMostrarTodos";
            btnMostrarTodos.Size = new Size(126, 40);
            btnMostrarTodos.TabIndex = 17;
            btnMostrarTodos.Text = "Mostrar todos";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeight = 29;
            dgvProductos.Location = new Point(23, 365);
            dgvProductos.Margin = new Padding(3, 4, 3, 4);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(983, 333);
            dgvProductos.TabIndex = 18;
            // 
            // lblValorTotal
            // 
            lblValorTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblValorTotal.AutoSize = true;
            lblValorTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValorTotal.Location = new Point(23, 719);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(255, 23);
            lblValorTotal.TabIndex = 19;
            lblValorTotal.Text = "Valor total del inventario: 0.00";
            // 
            // btnHabilitar
            // 
            btnHabilitar.Location = new Point(434, 299);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(94, 40);
            btnHabilitar.TabIndex = 20;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuEntrada, mnuConsulta, mnuSistema });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1029, 28);
            menuStrip1.TabIndex = 24;
            // 
            // mnuEntrada
            // 
            mnuEntrada.DropDownItems.AddRange(new ToolStripItem[] { mnuCategoria });
            mnuEntrada.Name = "mnuEntrada";
            mnuEntrada.Size = new Size(74, 24);
            mnuEntrada.Text = "Entrada";
            // 
            // mnuCategoria
            // 
            mnuCategoria.Name = "mnuCategoria";
            mnuCategoria.Size = new Size(157, 26);
            mnuCategoria.Text = "Categoría";
            // 
            // mnuConsulta
            // 
            mnuConsulta.DropDownItems.AddRange(new ToolStripItem[] { mnuConsultaProductos, mnuConsultaCategorias });
            mnuConsulta.Name = "mnuConsulta";
            mnuConsulta.Size = new Size(80, 24);
            mnuConsulta.Text = "Consulta";
            // 
            // mnuConsultaProductos
            // 
            mnuConsultaProductos.Name = "mnuConsultaProductos";
            mnuConsultaProductos.Size = new Size(163, 26);
            mnuConsultaProductos.Text = "Productos";
            // 
            // mnuConsultaCategorias
            // 
            mnuConsultaCategorias.Name = "mnuConsultaCategorias";
            mnuConsultaCategorias.Size = new Size(163, 26);
            mnuConsultaCategorias.Text = "Categorías";
            // 
            // mnuSistema
            // 
            mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe, mnuSalir });
            mnuSistema.Name = "mnuSistema";
            mnuSistema.Size = new Size(75, 24);
            mnuSistema.Text = "Sistema";
            // 
            // mnuAcercaDe
            // 
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Size = new Size(158, 26);
            mnuAcercaDe.Text = "Acerca de";
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(158, 26);
            mnuSalir.Text = "Salir";
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(457, 165);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(120, 40);
            btnCategorias.TabIndex = 21;
            btnCategorias.Text = "Categorías";
            // 
            // btnAcercaDe
            // 
            btnAcercaDe.Location = new Point(590, 165);
            btnAcercaDe.Name = "btnAcercaDe";
            btnAcercaDe.Size = new Size(120, 40);
            btnAcercaDe.TabIndex = 22;
            btnAcercaDe.Text = "Acerca de";
            // 
            // picLogo
            // 
            picLogo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(836, 34);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 145);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 23;
            picLogo.TabStop = false;
            // 
            // FrmProducto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 765);
            Controls.Add(btnHabilitar);
            Controls.Add(btnCategorias);
            Controls.Add(btnAcercaDe);
            Controls.Add(picLogo);
            Controls.Add(menuStrip1);
            Controls.Add(lblCodigo);
            Controls.Add(lblNombre);
            Controls.Add(lblPrecio);
            Controls.Add(lblStock);
            Controls.Add(lblCategoria);
            Controls.Add(txtCodigo);
            Controls.Add(txtNombre);
            Controls.Add(txtPrecio);
            Controls.Add(txtStock);
            Controls.Add(cboCategoria);
            Controls.Add(btnGuardar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(btnStockBajo);
            Controls.Add(btnMostrarTodos);
            Controls.Add(dgvProductos);
            Controls.Add(lblValorTotal);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmProducto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventario de productos";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblCodigo;
        private Label lblNombre;
        private Label lblPrecio;
        private Label lblStock;
        private Label lblCategoria;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private ComboBox cboCategoria;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnStockBajo;
        private Button btnMostrarTodos;
        private DataGridView dgvProductos;
        private Label lblValorTotal;
        private Button btnHabilitar;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuEntrada;
        private ToolStripMenuItem mnuCategoria;
        private ToolStripMenuItem mnuConsulta;
        private ToolStripMenuItem mnuConsultaProductos;
        private ToolStripMenuItem mnuConsultaCategorias;
        private ToolStripMenuItem mnuSistema;
        private ToolStripMenuItem mnuAcercaDe;
        private ToolStripMenuItem mnuSalir;
        private Button btnCategorias;
        private Button btnAcercaDe;
        private PictureBox picLogo;
    }
}