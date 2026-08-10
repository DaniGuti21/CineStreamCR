using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Genero
    {
        public int GeneroId { get; set; }

        [Required]
        [MaxLength(60)]
        public string Nombre { get; set; } = "";

        public ICollection<PeliculaGenero> PeliculaGeneros { get; set; }
            = new List<PeliculaGenero>();
    }
}
