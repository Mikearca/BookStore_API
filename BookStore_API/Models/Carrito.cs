namespace BookStore_API.Models
{
    public class Carrito
    {
        public int CarritoID { get; set; }
        public int UsuarioID { get; set; }
        public int LibroID { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaAgregado { get; set; } = DateTime.Now;

        public Usuario Usuario { get; set; }
        public Libro Libro { get; set; }
    }
}
