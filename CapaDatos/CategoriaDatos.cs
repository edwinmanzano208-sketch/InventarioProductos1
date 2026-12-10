using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class CategoriaDatos : BaseDatos
    {
        // El constructor le dice a la clase base cuál es su tabla y su llave
        public CategoriaDatos() : base("Categoria", "IdCategoria") { }

        public override DataTable Listar()
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdCategoria, Nombre FROM Categoria", con);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }
    }
}