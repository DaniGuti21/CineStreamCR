using CineStreamCR.DAL.Models;

namespace CineStreamCR.Models
{
    public class ReproductorViewModel
    {
        public Pelicula Pelicula { get; set; } = null!;
        public int? PeliculaAnteriorId { get; set; }
        public int? PeliculaSiguienteId { get; set; }
    }
}
