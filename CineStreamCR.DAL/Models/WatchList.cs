using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class WatchList
    {
        public int WatchListId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [MaxLength(500)]
        public string Descripcion { get; set; } = "";

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public ICollection<WatchListPelicula> WatchListPeliculas { get; set; }
            = new List<WatchListPelicula>();
    }
}
