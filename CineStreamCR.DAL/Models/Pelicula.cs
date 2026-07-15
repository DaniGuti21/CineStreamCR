namespace CineStreamCR.DAL.Models
{
    public class Pelicula
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public string Sinopsis { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public decimal Calificacion { get; set; }

        public string PosterUrl { get; set; } = "";

        public string VideoUrl { get; set; } = "";

        public int DirectorId { get; set; }

        public Director? Director { get; set; }

        public ICollection<ActorPelicula> ActorPeliculas { get; set; }
            = new List<ActorPelicula>();

        public ICollection<PeliculaGenero> PeliculaGeneros { get; set; }
            = new List<PeliculaGenero>();
    }
}