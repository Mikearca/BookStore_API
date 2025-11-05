using BookStore_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Resena> Resenas { get; set; }
        public DbSet<Carrito> Carrito { get; set; }
        public DbSet<Genero> Generos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Libro>()
                .HasOne<Genero>()
                .WithMany()
                .HasForeignKey("GeneroID")
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Resena>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Resena>()
                .HasOne(r => r.Libro)
                .WithMany()
                .HasForeignKey(r => r.LibroID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Carrito>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Carrito>()
                .HasOne(c => c.Libro)
                .WithMany()
                .HasForeignKey(c => c.LibroID)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
