using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmCategoria : Form
    {
        CategoriaNegocio categoriaNegocio = new CategoriaNegocio();

        public FrmCategoria()
        {
            InitializeComponent();

            // TODO: arranca deshabilitado hasta que se pulse nuevo
            txtNombre.Enabled = false;
            btnGuardar.Enabled = false;

            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
        }

        void btnNuevo_Click(object? sender, EventArgs e)
        {
            txtNombre.Enabled = true;
            btnGuardar.Enabled = true;
            txtNombre.Focus();
        }

        void btnGuardar_Click(object? sender, EventArgs e)
        {
            // try/catch para que un error no cierre el sistema de golpe
            try
            {
                string mensaje = categoriaNegocio.Insertar(txtNombre.Text);

                if (mensaje != "")
                {
                    MessageBox.Show(mensaje);
                    return;
                }

                MessageBox.Show("Categoría guardada correctamente.");
                txtNombre.Clear();
                txtNombre.Enabled = false;
                btnGuardar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
    }
}