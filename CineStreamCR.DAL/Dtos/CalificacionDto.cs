namespace CineStreamCR.DAL.Dtos
{
    public class CalificacionDto
    {
        public int CalificacionId { get; set; }

        public int Puntuacion { get; set; }

        public string Resena { get; set; } = "";

        public string UsuarioNombre { get; set; } = "";
    }
}
