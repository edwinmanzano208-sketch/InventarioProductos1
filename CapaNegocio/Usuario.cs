namespace CapaNegocio
{
    // Representa a un usuario que puede entrar al sistema (tabla Usuario)
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string Contrasena { get; set; } = "";
    }
}