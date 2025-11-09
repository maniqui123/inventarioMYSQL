namespace inventarioMYSQL.Clases
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Existencia { get; set; }
        public bool Descontinuado { get; set; }
    }
}