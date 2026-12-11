using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class CategoriaNegocio
    {
        private CategoriaDatos datos = new CategoriaDatos();

        public DataTable Listar()
        {
            return datos.Listar();
        }

        // Devuelve "" si se guardó, o el mensaje de error
        public string Insertar(string nombre)
        {
            Categoria c = new Categoria();
            c.Nombre = nombre.Trim();

            // La validación la hace la propia entidad (método virtual de Entidad)
            string error = c.Validar();
            if (error != "")
            {
                return error;
            }

            if (datos.ExisteNombre(c.Nombre))
            {
                return "Ya existe una categoría con ese nombre.";
            }

            datos.Insertar(c.Nombre);
            return "";
        }
    }
}