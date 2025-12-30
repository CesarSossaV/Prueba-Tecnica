namespace Prueba.Aplication.DTOs.Producto
{
    /// <summary>
    /// DTO básico de Producto para operaciones de lectura
    /// </summary>
    public class ProductoDto
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}