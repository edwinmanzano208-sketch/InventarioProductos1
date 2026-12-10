namespace CapaPresentacion
{
    public partial class FrmCategoria : Form
    {
        public FrmCategoria()
        {
            InitializeComponent();

            // TODO: arranca deshabilitado hasta que se pulse nuevo
            txtNombre.Enabled = false;
            btnGuardar.Enabled = false;

            btnNuevo.Click += btnNuevo_Click;
        }

        void btnNuevo_Click(object? sender, EventArgs e)
        {
            txtNombre.Enabled = true;
            btnGuardar.Enabled = true;
            txtNombre.Focus();
        }
    }
}
