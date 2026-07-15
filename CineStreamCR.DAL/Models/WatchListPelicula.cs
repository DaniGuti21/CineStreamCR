namespace CineStreamCR.DAL.Models
{
    public class WatchListPelicula
    {
        public int WatchListId { get; set; }

        public WatchList? WatchList { get; set; }

        public int PeliculaId { get; set; }

        public Pelicula? Pelicula { get; set; }
    }
}