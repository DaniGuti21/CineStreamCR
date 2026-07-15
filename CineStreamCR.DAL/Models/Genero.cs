namespace CineStreamCR.DAL.Models
{
    public class Genero
    {
        public int GeneroId { get; set; }

        public string Nombre { get; set; } = "";

        public ICollection<PeliculaGenero> PeliculaGeneros { get; set; }
            = new List<PeliculaGenero>();
    }
}