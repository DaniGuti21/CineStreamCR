namespace CineStreamCR.Models
{
    public enum TipoToast
    {
        Exito,
        Error,
        Advertencia,
        Informacion
    }

    public class Toast
    {
        public string Mensaje { get; set; } = "";

        public TipoToast Tipo { get; set; } = TipoToast.Informacion;
    }
}
