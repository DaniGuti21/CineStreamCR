namespace CineStreamCR.DAL.Models
{
    public class PeliculaGenero
    {
        public int PeliculaId { get; set; }

        public Pelicula? Pelicula { get; set; }

        public int GeneroId { get; set; }

        public Genero? Genero { get; set; }
    }
}