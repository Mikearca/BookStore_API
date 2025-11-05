using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore_API.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        [Column("Contrasena")]
        public string ContrasenaHash { get; set; }
        public int RolID { get; set; }
    }

}
