using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Pelicula> Peliculas { get; set; }

        public DbSet<Director> Directores { get; set; }

        public DbSet<Actor> Actores { get; set; }

        public DbSet<Genero> Generos { get; set; }

        public DbSet<ActorPelicula> ActorPeliculas { get; set; }

        public DbSet<PeliculaGenero> PeliculaGeneros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ActorPelicula>()
                .HasKey(ap => new
                {
                    ap.ActorId,
                    ap.PeliculaId
                });

            modelBuilder.Entity<PeliculaGenero>()
                .HasKey(pg => new
                {
                    pg.PeliculaId,
                    pg.GeneroId
                });

            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Calificacion)
                .HasPrecision(3, 1);
        }
    }
}