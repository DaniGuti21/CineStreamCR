namespace CineStreamCR.DAL.Dtos
{
    public class ResultadoPaginado<T>
    {
        public List<T> Elementos { get; set; } = new List<T>();

        public int PaginaActual { get; set; } = 1;

        public int TamanoPagina { get; set; } = 8;

        public int TotalElementos { get; set; }

        public int TotalPaginas =>
            TamanoPagina <= 0
                ? 0
                : (int)Math.Ceiling(TotalElementos / (double)TamanoPagina);

        public bool TienePaginaAnterior => PaginaActual > 1;

        public bool TienePaginaSiguiente => PaginaActual < TotalPaginas;

        public int PrimerElemento =>
            TotalElementos == 0
                ? 0
                : ((PaginaActual - 1) * TamanoPagina) + 1;

        public int UltimoElemento =>
            Math.Min(PaginaActual * TamanoPagina, TotalElementos);
    }
}
