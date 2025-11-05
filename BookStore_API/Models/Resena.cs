namespace BookStore_API.Models
{
    public class Resena
    {
        public int ResenaID { get; set; }
        public int UsuarioID { get; set; }
        public int LibroID { get; set; }
        public string Contenido { get; set; }
        public int Valoracion { get; set; }
        public DateTime FechaResena { get; set; } = DateTime.Now;

        public Usuario Usuario { get; set; }
        public Libro Libro { get; set; }
    }
}
