using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.Models
{
    public class ReproductorViewModel
    {
        public PeliculaDetalleDto Pelicula { get; set; } = new PeliculaDetalleDto();

        public int? PeliculaAnteriorId { get; set; }

        public int? PeliculaSiguienteId { get; set; }
    }
}
