using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly AppDbContext _context;

        public PeliculaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PeliculaAdminDto>> ObtenerPeliculas()
        {
            return await _context.Peliculas
                .OrderBy(p => p.Titulo)
                .Select(p => new PeliculaAdminDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    Calificacion = p.Calificacion,
                    DirectorNombre = p.Director != null ? p.Director.Nombre : ""
                })
                .ToListAsync();
        }

        public async Task<ResultadoPaginado<PeliculaTarjetaDto>> ObtenerPeliculasFiltradas(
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

            IQueryable<Pelicula> query = _context.Peliculas;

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
                _ => query.OrderBy(p => p.Titulo)
            };

            List<PeliculaTarjetaDto> elementos = await query
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .Select(p => new PeliculaTarjetaDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    Calificacion = p.Calificacion,
                    PosterUrl = p.PosterUrl,
                    TieneVideo = p.VideoUrl != ""
                })
                .ToListAsync();

            return new ResultadoPaginado<PeliculaTarjetaDto>
            {
                Elementos = elementos,
                PaginaActual = pagina,
                TamanoPagina = tamanoPagina,
                TotalElementos = totalElementos
            };
        }

        public async Task<List<int>> ObtenerAniosDisponibles()
        {
            return await _context.Peliculas
                .Select(p => p.Anio)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();
        }

        public async Task<PeliculaDetalleDto?> ObtenerDetalle(int id)
        {
            return await _context.Peliculas
                .Where(p => p.PeliculaId == id)
                .Select(p => new PeliculaDetalleDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    Sinopsis = p.Sinopsis,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    Calificacion = p.Calificacion,
                    PosterUrl = p.PosterUrl,
                    VideoUrl = p.VideoUrl,
                    DirectorId = p.Director != null ? p.DirectorId : (int?)null,
                    DirectorNombre = p.Director != null ? p.Director.Nombre : "",
                    Generos = p.PeliculaGeneros
                        .Select(pg => new PeliculaGeneroDto
                        {
                            GeneroId = pg.GeneroId,
                            Nombre = pg.Genero!.Nombre
                        })
                        .ToList(),
                    Actores = p.ActorPeliculas
                        .Select(ap => new PeliculaActorDto
                        {
                            ActorId = ap.ActorId,
                            Nombre = ap.Actor!.Nombre,
                            Personaje = ap.Personaje
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PeliculaFormDto?> ObtenerParaEditar(int id)
        {
            return await _context.Peliculas
                .Where(p => p.PeliculaId == id)
                .Select(p => new PeliculaFormDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    Sinopsis = p.Sinopsis,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    Calificacion = p.Calificacion,
                    PosterUrl = p.PosterUrl,
                    VideoUrl = p.VideoUrl,
                    DirectorId = p.DirectorId,
                    GenerosSeleccionados = p.PeliculaGeneros
                        .Select(pg => pg.GeneroId)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PeliculaAdminDto?> ObtenerAdminPorId(int id)
        {
            return await _context.Peliculas
                .Where(p => p.PeliculaId == id)
                .Select(p => new PeliculaAdminDto
                {
                    PeliculaId = p.PeliculaId,
                    Titulo = p.Titulo,
                    Anio = p.Anio,
                    DuracionMinutos = p.DuracionMinutos,
                    Calificacion = p.Calificacion,
                    DirectorNombre = p.Director != null ? p.Director.Nombre : ""
                })
                .FirstOrDefaultAsync();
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

        public async Task<int?> ObtenerAnterior(int peliculaIdActual)
        {
            string? titulo = await _context.Peliculas
                .Where(p => p.PeliculaId == peliculaIdActual)
                .Select(p => p.Titulo)
                .FirstOrDefaultAsync();

            if (titulo is null)
            {
                return null;
            }

            return await _context.Peliculas
                .Where(p => string.Compare(p.Titulo, titulo) < 0)
                .OrderByDescending(p => p.Titulo)
                .Select(p => (int?)p.PeliculaId)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> ObtenerSiguiente(int peliculaIdActual)
        {
            string? titulo = await _context.Peliculas
                .Where(p => p.PeliculaId == peliculaIdActual)
                .Select(p => p.Titulo)
                .FirstOrDefaultAsync();

            if (titulo is null)
            {
                return null;
            }

            return await _context.Peliculas
                .Where(p => string.Compare(p.Titulo, titulo) > 0)
                .OrderBy(p => p.Titulo)
                .Select(p => (int?)p.PeliculaId)
                .FirstOrDefaultAsync();
        }

        public async Task Agregar(PeliculaFormDto dto)
        {
            Pelicula pelicula = new Pelicula
            {
                Titulo = dto.Titulo.Trim(),
                Sinopsis = dto.Sinopsis.Trim(),
                Anio = dto.Anio,
                DuracionMinutos = dto.DuracionMinutos,
                Calificacion = dto.Calificacion,
                PosterUrl = dto.PosterUrl.Trim(),
                VideoUrl = dto.VideoUrl.Trim(),
                DirectorId = dto.DirectorId
            };

            foreach (int generoId in dto.GenerosSeleccionados.Distinct())
            {
                pelicula.PeliculaGeneros.Add(new PeliculaGenero { GeneroId = generoId });
            }

            _context.Peliculas.Add(pelicula);

            await _context.SaveChangesAsync();
        }

        public async Task Editar(PeliculaFormDto dto)
        {
            Pelicula? pelicula = await _context.Peliculas
                .Include(p => p.PeliculaGeneros)
                .FirstOrDefaultAsync(p => p.PeliculaId == dto.PeliculaId);

            if (pelicula is null)
            {
                return;
            }

            pelicula.Titulo = dto.Titulo.Trim();
            pelicula.Sinopsis = dto.Sinopsis.Trim();
            pelicula.Anio = dto.Anio;
            pelicula.DuracionMinutos = dto.DuracionMinutos;
            pelicula.Calificacion = dto.Calificacion;
            pelicula.PosterUrl = dto.PosterUrl.Trim();
            pelicula.VideoUrl = dto.VideoUrl.Trim();
            pelicula.DirectorId = dto.DirectorId;

            _context.PeliculaGeneros.RemoveRange(pelicula.PeliculaGeneros);

            foreach (int generoId in dto.GenerosSeleccionados.Distinct())
            {
                pelicula.PeliculaGeneros.Add(new PeliculaGenero
                {
                    PeliculaId = pelicula.PeliculaId,
                    GeneroId = generoId
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Pelicula? pelicula = await _context.Peliculas.FindAsync(id);

            if (pelicula is null)
            {
                return;
            }

            _context.Peliculas.Remove(pelicula);
            await _context.SaveChangesAsync();
        }
    }
}
