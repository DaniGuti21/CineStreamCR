namespace CineStreamCR.DAL.Models
{
    public class Director
    {
        public int DirectorId { get; set; }

        public string Nombre { get; set; } = "";

        public string Nacionalidad { get; set; } = "";

        public DateTime FechaNacimiento { get; set; }

        public string Biografia { get; set; } = "";

        public string FotoUrl { get; set; } = "";

        public ICollection<Pelicula> Peliculas { get; set; }
            = new List<Pelicula>();
    }
}