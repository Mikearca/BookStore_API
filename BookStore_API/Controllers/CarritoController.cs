using BookStore_API.Data;
using BookStore_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarritoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("agregar")]
        public IActionResult Agregar([FromBody] Carrito item)
        {
            _context.Carrito.Add(item);
            _context.SaveChanges();
            return Ok(new { message = "Producto agregado al carrito" });
        }

        [HttpGet("porUsuario/{usuarioId}")]
        public IActionResult GetPorUsuario(int usuarioId)
        {
            var carrito = _context.Carrito
                .Where(c => c.UsuarioID == usuarioId)
                .ToList();

            return Ok(carrito);
        }
    }
}
