using BookStore_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using System;
using BookStore_API.Data;

namespace BookStore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] Usuario model)
        {
            if (_context.Usuarios.Any(u => u.Email == model.Email))
                return BadRequest(new { message = "Este email ya está registrado" });

            var usuario = new Usuario
            {
                Nombre = model.Nombre,
                Email = model.Email,
                ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(model.ContrasenaHash),
                RolID = 2
            };

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            return Ok(new { message = "Usuario registrado exitosamente" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Login model)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == model.Email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.ContrasenaHash))
                return Unauthorized(new { message = "Credenciales inválidas" });

            return Ok(new
            {
                message = "Login exitoso",
                nombre = usuario.Nombre,
                rol = usuario.RolID,  
                id = usuario.UsuarioID  
            });
        }


        [HttpPut("update/{id}")]
        public IActionResult UpdateUsuario(int id, [FromBody] Usuario updatedUser)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.UsuarioID == id);

            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            usuario.Nombre = updatedUser.Nombre ?? usuario.Nombre;
            usuario.Email = updatedUser.Email ?? usuario.Email;

            if (!string.IsNullOrWhiteSpace(updatedUser.ContrasenaHash))
            {
                usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(updatedUser.ContrasenaHash);
            }

            if (updatedUser.RolID > 0)
            {
                usuario.RolID = updatedUser.RolID;
            }

            _context.SaveChanges();

            return Ok(new { message = "Usuario actualizado correctamente" });
        }

        [HttpGet("todos")]
        public IActionResult GetUsuarios()
        {
            var usuarios = _context.Usuarios
                .Select(u => new
                {
                    u.UsuarioID,
                    u.Nombre,
                    u.Email,
                    u.RolID
                })
                .ToList();

            return Ok(usuarios);
        }

        [HttpGet("admins")]
        public IActionResult GetAdministradores()
        {
            var admins = _context.Usuarios
                .Where(u => u.RolID == 1)
                .Select(u => new
                {
                    u.UsuarioID,
                    u.Nombre,
                    u.Email,
                    u.RolID
                })
                .ToList();

            return Ok(admins);
        }

        [HttpGet("users")]
        public IActionResult GetUsuariosNormales()
        {
            var clientes = _context.Usuarios
                .Where(u => u.RolID == 2)
                .Select(u => new
                {
                    u.UsuarioID,
                    u.Nombre,
                    u.Email,
                    u.RolID
                })
                .ToList();

            return Ok(clientes);
        }

        [HttpGet("traer/{id}")]
        public IActionResult GetUsuarioById(int id)
        {
            var usuario = _context.Usuarios
                .Where(u => u.UsuarioID == id)
                .Select(u => new
                {
                    u.UsuarioID,
                    u.Nombre,
                    u.Email,
                    u.RolID
                })
                .FirstOrDefault();

            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            return Ok(usuario);
        }

        [HttpDelete("borrar/{id}")]
        public IActionResult DeleteUsuario(int id)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.UsuarioID == id);

            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();

            return Ok(new { message = "El usuario fue exitosamente eliminado" });
        }

    }
}

