using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Dtos
{
    public class PeliculaTarjetaDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public decimal Calificacion { get; set; }

        public string PosterUrl { get; set; } = "";

        public bool TieneVideo { get; set; }
    }

    public class PeliculaAdminDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public decimal Calificacion { get; set; }

        public string DirectorNombre { get; set; } = "";
    }

    public class PeliculaGeneroDto
    {
        public int GeneroId { get; set; }

        public string Nombre { get; set; } = "";
    }

    public class PeliculaActorDto
    {
        public int ActorId { get; set; }

        public string Nombre { get; set; } = "";

        public string Personaje { get; set; } = "";
    }

    public class PeliculaDetalleDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public string Sinopsis { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public decimal Calificacion { get; set; }

        public string PosterUrl { get; set; } = "";

        public string VideoUrl { get; set; } = "";

        public int? DirectorId { get; set; }

        public string DirectorNombre { get; set; } = "";

        public List<PeliculaGeneroDto> Generos { get; set; } = new List<PeliculaGeneroDto>();

        public List<PeliculaActorDto> Actores { get; set; } = new List<PeliculaActorDto>();
    }

    public class PeliculaFormDto
    {
        public int PeliculaId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(200, MinimumLength = 1)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = "";

        [Required(ErrorMessage = "La sinopsis es obligatoria.")]
        [StringLength(2000, MinimumLength = 10)]
        [Display(Name = "Sinopsis")]
        public string Sinopsis { get; set; } = "";

        [Range(1888, 2100, ErrorMessage = "El año no es válido.")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Range(1, 600, ErrorMessage = "La duración debe estar entre 1 y 600 minutos.")]
        [Display(Name = "Duración (minutos)")]
        public int DuracionMinutos { get; set; }

        [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10.")]
        [Display(Name = "Calificación")]
        public decimal Calificacion { get; set; }

        [StringLength(500)]
        [Display(Name = "URL del póster")]
        public string PosterUrl { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "URL del video")]
        public string VideoUrl { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un director.")]
        [Display(Name = "Director")]
        public int DirectorId { get; set; }

        [MinLength(1, ErrorMessage = "Debe seleccionar al menos un género.")]
        [Display(Name = "Géneros")]
        public List<int> GenerosSeleccionados { get; set; } = new List<int>();
    }
}
