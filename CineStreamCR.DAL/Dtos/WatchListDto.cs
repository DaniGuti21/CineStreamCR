using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Dtos
{
    public class WatchListDto
    {
        public int WatchListId { get; set; }

        [Required(ErrorMessage = "El nombre de la lista es obligatorio.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = "";

        public int CantidadPeliculas { get; set; }
    }

    public class WatchListPeliculaDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public string PosterUrl { get; set; } = "";

        public int Anio { get; set; }
    }

    public class WatchListDetalleDto
    {
        public int WatchListId { get; set; }

        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";

        public List<WatchListPeliculaDto> Peliculas { get; set; } = new List<WatchListPeliculaDto>();
    }
}
