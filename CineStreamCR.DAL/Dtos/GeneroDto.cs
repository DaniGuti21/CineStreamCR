using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Dtos
{
    public class GeneroDto
    {
        public int GeneroId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = "";

        public int CantidadPeliculas { get; set; }
    }

    public class ComboDto
    {
        public int Id { get; set; }

        public string Texto { get; set; } = "";
    }
}
