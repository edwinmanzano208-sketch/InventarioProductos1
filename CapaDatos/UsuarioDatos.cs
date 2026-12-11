using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    // Acceso a la tabla Usuario.
    // Solo habla con la base de datos: no valida reglas.
    public class UsuarioDatos : BaseDatos
    {        // El constructor le dice a la clase base cuál es su tabla y su llave
        public UsuarioDatos() : base("Usuario", "IdUsuario") { }
        // Devuelve true si existe un usuario con ese nombre y contraseña
        public bool ValidarLogin(string nombreUsuario, string contrasena)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                // Se usan parámetros (@) para evitar inyección SQL
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Usuario WHERE NombreUsuario = @Nombre AND Contrasena = @Contrasena", con);
                cmd.Parameters.AddWithValue("@Nombre", nombreUsuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                con.Open();
                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }
    }
}