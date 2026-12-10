namespace CapaNegocio
{
    // Esta es la clase base de las entidades: lo que tienen en común Categoria y Producto
    public class Entidad
    {
        public string Nombre { get; set; } = "";

        // Este es el método virtual que devuelve "" si está bien, o el mensaje de error
        public virtual string Validar()
        {
            if (Nombre.Trim() == "")
            {
                return "El nombre es obligatorio.";
            }
            return "";
        }
    }
}