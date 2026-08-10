using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Director
    {
        public int DirectorId { get; set; }

        [Required]
        [MaxLength(120)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(60)]
        public string Nacionalidad { get; set; } = "";

        public DateTime FechaNacimiento { get; set; }

        [MaxLength(2000)]
        public string Biografia { get; set; } = "";

        [MaxLength(500)]
        public string FotoUrl { get; set; } = "";

        public ICollection<Pelicula> Peliculas { get; set; }
            = new List<Pelicula>();
    }
}
