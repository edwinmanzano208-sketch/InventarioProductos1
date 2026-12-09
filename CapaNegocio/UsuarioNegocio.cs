using CapaDatos;

namespace CapaNegocio
{
    // Reglas del login. Valida los datos y le pregunta a la capa de datos.
    public class UsuarioNegocio
    {
        private UsuarioDatos datos = new UsuarioDatos();

        // Devuelve true si el usuario y la contraseña son correctos.
        // Si falta algún dato, lanza un error que el formulario muestra.
        public bool Login(string nombreUsuario, string contrasena)
        {
            if (nombreUsuario.Trim() == "")
            {
                throw new Exception("Escribe el nombre de usuario.");
            }

            if (contrasena.Trim() == "")
            {
                throw new Exception("Escribe la contraseña.");
            }

            return datos.ValidarLogin(nombreUsuario.Trim(), contrasena);
        }
    }
}