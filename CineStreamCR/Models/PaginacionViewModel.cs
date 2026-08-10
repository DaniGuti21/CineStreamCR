namespace CineStreamCR.Models
{
    public class PaginacionViewModel
    {
        public int PaginaActual { get; set; } = 1;

        public int TotalPaginas { get; set; }

        public int TotalElementos { get; set; }

        public int PrimerElemento { get; set; }

        public int UltimoElemento { get; set; }

        public string Accion { get; set; } = "Index";

        public string Controlador { get; set; } = "";

        public int VentanaPaginas { get; set; } = 5;

        public Dictionary<string, string> Filtros { get; set; } = new Dictionary<string, string>();
    }
}
