namespace CapaNegocio
{
    public class Producto : Entidad
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }

        // Override: primero se usa la validación de la clase base, luego las propias
        public override string Validar()
        {
            string error = base.Validar();
            if (error != "")
            {
                return error;
            }
            if (Codigo.Trim() == "")
            {
                return "El código es obligatorio.";
            }
            if (Precio <= 0)
            {
                return "El precio debe ser mayor que 0.";
            }
            if (Stock < 0)
            {
                return "El stock no puede ser negativo.";
            }
            if (IdCategoria <= 0)
            {
                return "Debe seleccionar una categoría.";
            }
            return "";
        }
    }
}