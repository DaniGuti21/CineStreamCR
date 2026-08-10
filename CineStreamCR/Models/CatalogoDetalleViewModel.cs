using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.Models
{
    public class CatalogoDetalleViewModel
    {
        public PeliculaDetalleDto Pelicula { get; set; } = new PeliculaDetalleDto();

        public List<ComboDto> WatchLists { get; set; } = new List<ComboDto>();

        public List<int> WatchListIdsConPelicula { get; set; } = new List<int>();

        public List<CalificacionDto> Calificaciones { get; set; } = new List<CalificacionDto>();

        public double Promedio { get; set; }
    }
}
