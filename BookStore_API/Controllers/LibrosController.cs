using Azure.Core;
using BookStore_API.Data;
using BookStore_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("agregar")]
        public IActionResult AgregarLibro([FromBody] Libro libro)
        {
            if (libro == null)
                return BadRequest(new { message = "Datos inválidos" });

            _context.Libros.Add(libro);
            _context.SaveChanges();

            return Ok(new { message = "Libro registrado correctamente" });
        }

        [HttpDelete("eliminar/{id}")]
        public IActionResult EliminarLibro(int id)
        {
            var libro = _context.Libros.FirstOrDefault(l => l.LibroID == id);

            if (libro == null)
            {
                return NotFound(new { message = "Libro no encontrado" });
            }

            _context.Libros.Remove(libro);
            _context.SaveChanges();

            return Ok(new { message = "Libro eliminado correctamente" });
        }

        [HttpGet("todos")]
        public IActionResult ObtenerTodosLosLibros()
        {
            var libros = _context.Libros
                .Select(l => new
                {
                    l.LibroID,
                    l.Nombre,
                    l.GeneroID,
                    l.Sinopsis,
                    FechaPublicacion = l.FechaPublicacion.ToString("yyyy-MM-dd"),
                    l.Formato,
                    FotoUrl = $"{Request.Scheme}://{Request.Host}/imagenes/{l.FotoUrl}"
                })
                .ToList();

            return Ok(libros);
        }
    }

}
