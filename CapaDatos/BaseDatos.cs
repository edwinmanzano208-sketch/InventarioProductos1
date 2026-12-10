using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    // Clase base: de aquí heredan ProductoDatos y CategoriaDatos
    public class BaseDatos : ICrud
    {
        protected string nombreTabla;
        protected string campoId;

        public BaseDatos(string nombreTabla, string campoId)
        {
            this.nombreTabla = nombreTabla;
            this.campoId = campoId;
        }

        // Método virtual: las clases hijas lo pueden cambiar con override
        public virtual DataTable Listar()
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM " + nombreTabla, con);
                DataTable resultado = new DataTable();
                da.Fill(resultado);
                return resultado;
            }
        }

        // Método virtual: sirve igual para cualquier tabla
        public virtual void Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM " + nombreTabla + " WHERE " + campoId + " = @Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}