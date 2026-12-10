using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaProductos : Form
    {
        ProductoNegocio productoNegocio = new ProductoNegocio();
        const int StockMinimo = 5;

        public FrmConsultaProductos()
        {
            InitializeComponent();

            Load += FrmConsultaProductos_Load;
            btnBuscar.Click += btnBuscar_Click;
            btnStockBajo.Click += btnStockBajo_Click;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            dgvProductos.DataBindingComplete += dgvProductos_DataBindingComplete;
        }

        void FrmConsultaProductos_Load(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource = productoNegocio.Listar();

                // Al abrir el formulario, avisa si hay productos con poco stock
                if (lblAviso.Text != "")
                {
                    MessageBox.Show(lblAviso.Text, "Poco stock",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);
            }
        }

        void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource = productoNegocio.Buscar(txtBuscar.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        // Permite buscar presionando Enter dentro de la caja de texto
        void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscar_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        void btnStockBajo_Click(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource = productoNegocio.ListarStockBajo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            try
            {
                txtBuscar.Clear();
                dgvProductos.DataSource = productoNegocio.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        // Se ejecuta cada vez que la tabla recibe datos nuevos:
        // pinta las filas con poco stock y actualiza el aviso
        void dgvProductos_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int cantidad = 0;

            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (int.TryParse(Convert.ToString(fila.Cells["Stock"].Value), out int stock)
                    && stock < StockMinimo)
                {
                    fila.DefaultCellStyle.BackColor = Color.LightSalmon;
                    cantidad++;
                }
            }

            if (cantidad > 0)
            {
                lblAviso.Text = "⚠ " + cantidad + " producto(s) con menos de " + StockMinimo + " unidades";
            }
            else
            {
                lblAviso.Text = "";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}