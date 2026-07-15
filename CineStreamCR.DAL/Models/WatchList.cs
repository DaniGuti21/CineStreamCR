namespace CineStreamCR.DAL.Models
{
    public class WatchList
    {
        public int WatchListId { get; set; }

        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public ICollection<WatchListPelicula> WatchListPeliculas { get; set; }
            = new List<WatchListPelicula>();
    }
}