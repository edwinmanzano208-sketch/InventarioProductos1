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
        // Comprueba si ya hay una categoría con ese nombre
        public bool ExisteNombre(string nombre)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Categoria WHERE Nombre = @Nombre", con);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                con.Open();
                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        public void Insertar(string nombre)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Categoria (Nombre) VALUES (@Nombre)", con);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }



    }
}