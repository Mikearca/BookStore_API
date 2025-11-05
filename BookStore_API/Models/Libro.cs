using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore_API.Models
{
    public class Libro
    {
        public int LibroID { get; set; }
        public string Nombre { get; set; }
        public int? GeneroID { get; set; }
        public string Sinopsis { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public string Formato { get; set; }
        [Column("Foto")]
        public string FotoUrl { get; set; } 
    }

}
