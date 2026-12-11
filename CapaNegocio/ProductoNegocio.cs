using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class ProductoNegocio
    {
        private ProductoDatos datos = new ProductoDatos();

        // Consultas
        public DataTable Listar()
        {
            return datos.Listar();
        }

        public DataTable Buscar(string texto)
        {
            if (texto.Trim() == "")
            {
                return datos.Listar();
            }
            return datos.Buscar(texto.Trim());
        }

        public DataTable ListarStockBajo()
        {
            return datos.ListarStockBajo();
        }

        public decimal ValorTotalInventario()
        {
            return datos.ValorTotalInventario();
        }

        // Validaciones: devuelve "" si todo está bien, o el mensaje de error
        private string Validar(Producto p, string precio, string stock)
        {
            // Primero se revisa que precio y stock sean números
            decimal precioNumero;
            if (!decimal.TryParse(precio, out precioNumero))
            {
                return "El precio debe ser un número.";
            }
            int stockNumero;
            if (!int.TryParse(stock, out stockNumero))
            {
                return "El stock debe ser un número entero.";
            }
            p.Precio = precioNumero;
            p.Stock = stockNumero;

            // Las demás reglas las revisa la propia entidad
            string error = p.Validar();
            if (error != "")
            {
                return error;
            }

            if (datos.ExisteCodigo(p.Codigo, p.IdProducto))
            {
                return "Ya existe un producto con ese código.";
            }
            return "";
        }

        // Estos métodos devuelven "" si se hizo, o el mensaje de error
        public string Insertar(string codigo, string nombre, string precio, string stock, int idCategoria)
        {
            Producto p = new Producto();
            p.Codigo = codigo.Trim();
            p.Nombre = nombre.Trim();
            p.IdCategoria = idCategoria;

            string error = Validar(p, precio, stock);
            if (error != "")
            {
                return error;
            }

            datos.Insertar(p.Codigo, p.Nombre, p.Precio, p.Stock, p.IdCategoria);
            return "";
        }

        public string Modificar(int idProducto, string codigo, string nombre, string precio, string stock, int idCategoria)
        {
            if (idProducto <= 0)
            {
                return "Seleccione un producto de la lista.";
            }

            Producto p = new Producto();
            p.IdProducto = idProducto;
            p.Codigo = codigo.Trim();
            p.Nombre = nombre.Trim();
            p.IdCategoria = idCategoria;

            string error = Validar(p, precio, stock);
            if (error != "")
            {
                return error;
            }

            datos.Modificar(p.IdProducto, p.Codigo, p.Nombre, p.Precio, p.Stock, p.IdCategoria);
            return "";
        }

        public string Eliminar(int idProducto)
        {
            if (idProducto <= 0)
            {
                return "Seleccione un producto de la lista.";
            }

            datos.Eliminar(idProducto);
            return "";
        }
    }
}