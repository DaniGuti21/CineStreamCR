namespace CineStreamCR.DAL.Models
{
    public class Actor
    {
        public int ActorId { get; set; }

        public string Nombre { get; set; } = "";

        public string Nacionalidad { get; set; } = "";

        public DateTime FechaNacimiento { get; set; }

        public string Biografia { get; set; } = "";

        public string FotoUrl { get; set; } = "";

        public ICollection<ActorPelicula> ActorPeliculas { get; set; }
            = new List<ActorPelicula>();
    }
}