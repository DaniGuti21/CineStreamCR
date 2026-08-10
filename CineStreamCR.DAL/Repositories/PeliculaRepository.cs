using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class PeliculaRepository
    {
        private readonly AppDbContext _context;

        public PeliculaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pelicula>> ObtenerPeliculas()
        {
            return await _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.PeliculaGeneros)
                    .ThenInclude(pg => pg.Genero)
                .ToListAsync();
        }

        public async Task<ResultadoPaginado<Pelicula>> ObtenerPeliculasFiltradas(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina,
            int tamanoPagina)
        {
            if (pagina < 1)
            {
                pagina = 1;
            }

            if (tamanoPagina < 1)
            {
                tamanoPagina = 8;
            }

            var query = _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.PeliculaGeneros)
                    .ThenInclude(pg => pg.Genero)
                .AsQueryable();

            // Filtro de búsqueda por título (lo deja preparado para el buscador en tiempo real)
            if (!string.IsNullOrWhiteSpace(texto))
            {
                query = query.Where(p => p.Titulo.Contains(texto));
            }

            if (generoId.HasValue)
            {
                query = query.Where(p => p.PeliculaGeneros.Any(pg => pg.GeneroId == generoId.Value));
            }

            if (anio.HasValue)
            {
                query = query.Where(p => p.Anio == anio.Value);
            }

            int totalElementos = await query.CountAsync();

            int totalPaginas = (int)Math.Ceiling(totalElementos / (double)tamanoPagina);

            if (totalPaginas > 0 && pagina > totalPaginas)
            {
                pagina = totalPaginas;
            }

            query = orden switch
            {
                "titulo_desc" => query.OrderByDescending(p => p.Titulo),
                "anio_asc" => query.OrderBy(p => p.Anio),
                "anio_desc" => query.OrderByDescending(p => p.Anio),
                "calificacion_asc" => query.OrderBy(p => p.Calificacion),
                "calificacion_desc" => query.OrderByDescending(p => p.Calificacion),
                _ => query.OrderBy(p => p.Titulo) // "titulo_asc" o valor por defecto
            };

            List<Pelicula> elementos = await query
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new ResultadoPaginado<Pelicula>
            {
                Elementos = elementos,
                PaginaActual = pagina,
                TamanoPagina = tamanoPagina,
                TotalElementos = totalElementos
            };
        }

        // Trae los años distintos que existen en el catálogo, para llenar el dropdown de años
        public async Task<List<int>> ObtenerAniosDisponibles()
        {
            return await _context.Peliculas
                .Select(p => p.Anio)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();
        }

        public async Task<Pelicula?> ObtenerPorId(int id)
        {
            return await _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.PeliculaGeneros)
                    .ThenInclude(pg => pg.Genero)
                .Include(p => p.ActorPeliculas)
                    .ThenInclude(ap => ap.Actor)
                .FirstOrDefaultAsync(p => p.PeliculaId == id);
        }

        public async Task<MiniReproductorDto?> ObtenerParaMiniReproductor(int id)
        {
            return await _context.Peliculas
                .Where(p => p.PeliculaId == id)
                .Select(p => new MiniReproductorDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    PosterUrl = p.PosterUrl,
                    VideoUrl = p.VideoUrl,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    DirectorNombre = p.Director != null ? p.Director.Nombre : ""
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Pelicula?> ObtenerAnterior(int peliculaIdActual)
        {
            var actual = await _context.Peliculas.FindAsync(peliculaIdActual);
            if (actual == null) return null;

            return await _context.Peliculas
                .Where(p => string.Compare(p.Titulo, actual.Titulo) < 0)
                .OrderByDescending(p => p.Titulo)
                .FirstOrDefaultAsync();
        }

        public async Task<Pelicula?> ObtenerSiguiente(int peliculaIdActual)
        {
            var actual = await _context.Peliculas.FindAsync(peliculaIdActual);
            if (actual == null) return null;

            return await _context.Peliculas
                .Where(p => string.Compare(p.Titulo, actual.Titulo) > 0)
                .OrderBy(p => p.Titulo)
                .FirstOrDefaultAsync();
        }

        public async Task Agregar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            foreach (int generoId in generosSeleccionados)
            {
                pelicula.PeliculaGeneros.Add(
                    new PeliculaGenero
                    {
                        GeneroId = generoId
                    });
            }

            _context.Peliculas.Add(pelicula);

            await _context.SaveChangesAsync();
        }

        public async Task Editar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            Pelicula? peliculaExistente =
                await _context.Peliculas
                    .Include(p => p.PeliculaGeneros)
                    .FirstOrDefaultAsync(
                        p => p.PeliculaId == pelicula.PeliculaId);

            if (peliculaExistente == null)
            {
                return;
            }

            peliculaExistente.Titulo = pelicula.Titulo;
            peliculaExistente.Sinopsis = pelicula.Sinopsis;
            peliculaExistente.Anio = pelicula.Anio;
            peliculaExistente.DuracionMinutos =
                pelicula.DuracionMinutos;
            peliculaExistente.Calificacion =
                pelicula.Calificacion;
            peliculaExistente.PosterUrl =
                pelicula.PosterUrl;
            peliculaExistente.VideoUrl =
                pelicula.VideoUrl;
            peliculaExistente.DirectorId =
                pelicula.DirectorId;

            _context.PeliculaGeneros.RemoveRange(
                peliculaExistente.PeliculaGeneros);

            foreach (int generoId in generosSeleccionados)
            {
                peliculaExistente.PeliculaGeneros.Add(
                    new PeliculaGenero
                    {
                        PeliculaId = peliculaExistente.PeliculaId,
                        GeneroId = generoId
                    });
            }

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Pelicula? pelicula =
                await _context.Peliculas.FindAsync(id);

            if (pelicula != null)
            {
                _context.Peliculas.Remove(pelicula);

                await _context.SaveChangesAsync();
            }
        }
    }
}