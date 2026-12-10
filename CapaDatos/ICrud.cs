using System.Data;

namespace CapaDatos
{
    
    public interface ICrud
    {
        DataTable Listar();
        void Eliminar(int id);
    }
}