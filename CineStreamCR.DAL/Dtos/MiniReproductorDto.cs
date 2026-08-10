namespace CineStreamCR.DAL.Dtos
{
    public class MiniReproductorDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public string PosterUrl { get; set; } = "";

        public string VideoUrl { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public string DirectorNombre { get; set; } = "";
    }
}
