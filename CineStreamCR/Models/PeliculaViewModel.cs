using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.Models
{
    public class PeliculaViewModel
    {
        public int PeliculaId { get; set; }

        [Required]
        public string Titulo { get; set; } = "";

        [Required]
        public string Sinopsis { get; set; } = "";

        [Required]
        public int Anio { get; set; }

        [Required]
        public int DuracionMinutos { get; set; }

        [Required]
        public decimal Calificacion { get; set; }

        public string PosterUrl { get; set; } = "";

        public string VideoUrl { get; set; } = "";

        [Required]
        public int DirectorId { get; set; }

        public List<int> GenerosSeleccionados { get; set; }
            = new List<int>();
    }
}