namespace CineStreamCR.DAL.Models
{
    public class Calificacion
    {
        public int CalificacionId { get; set; }

        public int Puntuacion { get; set; }

        public string Resena { get; set; } = "";

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public int PeliculaId { get; set; }

        public Pelicula? Pelicula { get; set; }
    }
}