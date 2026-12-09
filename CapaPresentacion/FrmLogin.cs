using CapaNegocio;

namespace CapaPresentacion
{
    // Formulario de inicio de sesión.
    // Se abre desde el formulario principal con ShowDialog().
    // Si el usuario y la contraseña son correctos, devuelve DialogResult.OK y se cierra.
    public partial class FrmLogin : Form
    {
        UsuarioNegocio usuarioNegocio = new UsuarioNegocio();

        public FrmLogin()
        {
            InitializeComponent();

            btnEntrar.Click += btnEntrar_Click;
            btnCancelar.Click += btnCancelar_Click;
        }

        void btnEntrar_Click(object? sender, EventArgs e)
        {
            // try/catch para que un error no cierre el sistema de golpe
            try
            {
                bool valido = usuarioNegocio.Login(txtUsuario.Text, txtContrasena.Text);

                if (valido)
                {
                    // Al asignar OK, el login se cierra y el principal sigue abierto
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}