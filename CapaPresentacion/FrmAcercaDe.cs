namespace CapaPresentacion
{
    public partial class FrmAcercaDe : Form
    {
        public FrmAcercaDe()
        {
            InitializeComponent();
            btnCerrar.Click += (s, e) => Close();
        }
    }
}
