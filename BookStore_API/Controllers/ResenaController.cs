using BookStore_API.Data;
using BookStore_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResenaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResenaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("agregar")]
        public IActionResult Agregar([FromBody] Resena resena)
        {
            _context.Resenas.Add(resena);
            _context.SaveChanges();
            return Ok(new { message = "Reseña guardada correctamente" });
        }

        [HttpGet("porLibro/{libroId}")]
        public IActionResult GetPorLibro(int libroId)
        {
            var resenas = _context.Resenas
                .Where(r => r.LibroID == libroId)
                .ToList();

            return Ok(resenas);
        }
    }
}
