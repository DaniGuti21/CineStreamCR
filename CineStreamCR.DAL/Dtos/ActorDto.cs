using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Dtos
{
    public class ActorDto
    {
        public int ActorId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120, MinimumLength = 2)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "La nacionalidad es obligatoria.")]
        [StringLength(60)]
        [Display(Name = "Nacionalidad")]
        public string Nacionalidad { get; set; } = "";

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [StringLength(2000)]
        [Display(Name = "Biografía")]
        public string Biografia { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "URL de la foto")]
        public string FotoUrl { get; set; } = "";

        public int CantidadPeliculas { get; set; }
    }

    public class ActorPeliculaDto
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = "";

        public string PosterUrl { get; set; } = "";

        public int Anio { get; set; }

        public string Personaje { get; set; } = "";
    }

    public class ActorPerfilDto
    {
        public int ActorId { get; set; }

        public string Nombre { get; set; } = "";

        public string Nacionalidad { get; set; } = "";

        public DateTime FechaNacimiento { get; set; }

        public string Biografia { get; set; } = "";

        public string FotoUrl { get; set; } = "";

        public List<ActorPeliculaDto> Peliculas { get; set; } = new List<ActorPeliculaDto>();
    }
}
