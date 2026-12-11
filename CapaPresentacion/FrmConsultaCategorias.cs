using System.Data;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaCategorias : Form
    {
        CategoriaNegocio categoriaNegocio = new CategoriaNegocio();

        // OJO: este codigo asume que categoriaNegocio.Listar() devuelve un DataTable
        // con las columnas "IdCategoria" y "Nombre". Si te marca error, pegame
        // el codigo de CategoriaNegocio.cs y lo ajusto.
        DataTable tablaCategorias;

        public FrmConsultaCategorias()
        {
            InitializeComponent();

            Load += FrmConsultaCategorias_Load;
            btnBuscar.Click += btnBuscar_Click;
            btnMostrarTodas.Click += btnMostrarTodas_Click;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
        }

        void FrmConsultaCategorias_Load(object sender, EventArgs e)
        {
            try
            {
                tablaCategorias = categoriaNegocio.Listar();
                dgvCategorias.DataSource = tablaCategorias;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las categorías: " + ex.Message);
            }
        }

        void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                // Las comillas simples se duplican para que no rompan el filtro
                string texto = txtBuscar.Text.Trim().Replace("'", "''");
                tablaCategorias.DefaultView.RowFilter = "Nombre LIKE '%" + texto + "%'";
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

        void btnMostrarTodas_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            tablaCategorias.DefaultView.RowFilter = "";
        }
    }
}
