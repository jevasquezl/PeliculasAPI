using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Servicios;
using PeliculasAPI.Utilidades;
using System.Linq;


namespace PeliculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PeliculasController : CustomBaseController
    {
        private readonly IOutputCacheStore outputCacheStore;
        private readonly AplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IAlmacenadorArchivos? almacenadorArchivos;
        private readonly IServicioUsuarios servicioUsuarios;
        private const string cacheTag = "peliculas";
        private readonly string contenedor = "peliculas";

        public PeliculasController(IOutputCacheStore outputCacheStore,
                AplicationDbContext context,
                IMapper mapper,
                IAlmacenadorArchivos? almacenadorArchivos,
                IServicioUsuarios servicioUsuarios

            ) : base(context, mapper, outputCacheStore, cacheTag)
        {
            this.outputCacheStore = outputCacheStore;
            this.context = context;
            this.mapper = mapper;
            this.almacenadorArchivos = almacenadorArchivos;
            this.servicioUsuarios = servicioUsuarios;
        }

        [HttpGet("PostGet")]
        public async Task<ActionResult<PeliculasPostGetDTO>> PostGet()
        {
            var cines = await context.Cines.ProjectTo<CineDTO>(mapper.ConfigurationProvider).ToListAsync();
            var generos = await context.Generos.ProjectTo<GeneroDTO>(mapper.ConfigurationProvider).ToListAsync();
            return new PeliculasPostGetDTO
            {
                Cines = cines,
                Generos = generos
            };
        }

        [HttpGet("PutGet/{id:int}")]
        public async Task<ActionResult<PeliculasPutGetDTO>> PutGet(int id)
        {
            var pelicula = await context.Peliculas.ProjectTo<PeliculaDetallesDTO>(mapper.ConfigurationProvider)
                            .FirstOrDefaultAsync(x => x.Id == id);
            if( pelicula is null)
            {
                return NotFound();
            }
            var generosSeleccionadoIds = pelicula.Generos.Select(g => g.Id).ToList();
            var generosNoSeleccionados = await context.Generos
                .Where(g => !generosSeleccionadoIds.Contains(g.Id))
                .ProjectTo<GeneroDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            var cinesSeleccionadoIds = pelicula.Cines.Select(g => g.Id).ToList();
            var cinesNoSeleccionados = await context.Cines
                .Where(g => !cinesSeleccionadoIds.Contains(g.Id))
                .ProjectTo<CineDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            var autores = pelicula.Actores.Select(g => g.Id).ToList();


            return new PeliculasPutGetDTO
            {
                Pelicula = pelicula,
                GenerosSeleccionados = pelicula.Generos,
                GenerosNoSeleccionados = generosNoSeleccionados,
                CinesSeleccionados = pelicula.Cines,
                CinesNoSeleccionados = cinesNoSeleccionados,
                Actores = pelicula.Actores
            };
        }

        [HttpGet]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<List<PeliculaDTO>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {
            return await Get<Pelicula, PeliculaDTO>(paginacionDTO, ordernarPor: c => c.Titulo);
        }

        [HttpGet("landingpage")]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        [AllowAnonymous]
        public async Task<ActionResult<LandingPageDTO>> Get()
        {
            var top = 6;
            var hoy = DateTime.Today;
            var proximosEstrenos = await context.Peliculas
                .Where(p => p.FechaEstreno > hoy)
                .OrderBy(p => p.FechaEstreno)
                .Take(top)
                .ProjectTo<PeliculaDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            var enCines = await context.Peliculas
                .Where(p => p.PeliculasCines.Select(pc => pc.PeliculaId).Contains(p.Id))
                .OrderBy(p => p.FechaEstreno)
                .Take(top)
                .ProjectTo<PeliculaDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            var resultado = new LandingPageDTO();
            resultado.EnCines = enCines;
            resultado.ProximosEstrenos = proximosEstrenos;
            return resultado;
        }


        [HttpGet("{id:int}", Name = "GetPeliculaById")]
        [AllowAnonymous]
        public async Task<ActionResult<PeliculaDetallesDTO>> GetPeliculaById(int id)
        {
            var pelicula = await context.Peliculas
                .ProjectTo<PeliculaDetallesDTO>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pelicula is null)
            {
                return NotFound();
            }

            var promedioVoto = 0.0;
            var usuarioVoto = 0;

            if (await context.RatingPeliculas.AnyAsync(x => x.PeliculaId == id))
            {
                promedioVoto = await context.RatingPeliculas.Where(x => x.PeliculaId == id)
                    .AverageAsync(r => r.Puntuacion);
                if (HttpContext.User.Identity!.IsAuthenticated)
                {
                    var usuarioId = await servicioUsuarios.ObtenerUsuarioId();
                    var ratingDB = await context.RatingPeliculas
                        .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PeliculaId == id);
                    
                    if(ratingDB is not null)
                    {
                        usuarioVoto = ratingDB.Puntuacion;
                    }
                
                }

            }
            pelicula.PromedioVoto = promedioVoto;
            pelicula.VotoUsuario = usuarioVoto;

            return pelicula;
        }

        [HttpGet("filtrarPeliculas")]
        [AllowAnonymous]
        public async Task<ActionResult<List<PeliculaDTO>>> FiltrarPeliculas([FromQuery] PeliculasFiltrarDTO peliculasFiltrarDTO)
        {
            var peliculasQueryable = context.Peliculas.AsQueryable();
            if(!string.IsNullOrWhiteSpace(peliculasFiltrarDTO.Titulo))
            {
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.Titulo.Contains(peliculasFiltrarDTO.Titulo));
            }
            //if(peliculasFiltrarDTO.EnCines)
            //{
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.PeliculasCines.Select(pc => pc.PeliculaId).Contains(p.Id));
            //}
            //if (peliculasFiltrarDTO.ProximosEstrenos)
            //{
            //    var hoy = DateTime.Today;
            //    peliculasQueryable = peliculasQueryable.
            //        Where(p => p.FechaEstreno > hoy);
            //}
            if (peliculasFiltrarDTO.GeneroId != 0)
            {
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.PeliculasGeneros.Select(pg => pg.GeneroId).Contains(peliculasFiltrarDTO.GeneroId));
            }
            await HttpContext.InsertarParametrosPaginacionEnCabecera(peliculasQueryable);
            
            var peliculas = await peliculasQueryable.Paginar(peliculasFiltrarDTO.Paginacion)
                .ProjectTo<PeliculaDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            return peliculas;
        }

        [HttpGet("filtrarEstrenos")]
        public async Task<ActionResult<List<PeliculaDTO>>> FiltrarEstrenos([FromQuery] PeliculasFiltrarDTO peliculasFiltrarDTO)
        {
            var peliculasQueryable = context.Peliculas.AsQueryable();
            if (!string.IsNullOrWhiteSpace(peliculasFiltrarDTO.Titulo))
            {
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.Titulo.Contains(peliculasFiltrarDTO.Titulo));
            }
            //if (peliculasFiltrarDTO.EnCines)
            //{
            //    peliculasQueryable = peliculasQueryable.
            //        Where(p => p.PeliculasCines.Select(pc => pc.PeliculaId).Contains(p.Id));
            //}
            //if (peliculasFiltrarDTO.ProximosEstrenos)
            //{
                var hoy = DateTime.Today;
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.FechaEstreno > hoy);
            //}
            if (peliculasFiltrarDTO.GeneroId != 0)
            {
                peliculasQueryable = peliculasQueryable.
                    Where(p => p.PeliculasGeneros.Select(pg => pg.GeneroId).Contains(peliculasFiltrarDTO.GeneroId));
            }
            await HttpContext.InsertarParametrosPaginacionEnCabecera(peliculasQueryable);

            var peliculas = await peliculasQueryable.Paginar(peliculasFiltrarDTO.Paginacion)
                .ProjectTo<PeliculaDTO>(mapper.ConfigurationProvider)
                .ToListAsync();

            return peliculas;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] PeliculaCreacionDTO peliculaCreacionDTO)
        {
            var pelicula = mapper.Map<Pelicula>(peliculaCreacionDTO);
            if (peliculaCreacionDTO.Poster is not null)
            {
                pelicula.Poster = await almacenadorArchivos!.Almacenar(contenedor, peliculaCreacionDTO.Poster);
            }
            AsignarOrdenActores(pelicula);
            context.Add(pelicula);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            var peliculaDTO = mapper.Map<PeliculaDTO>(pelicula);
            return CreatedAtRoute("GetPeliculaById", new { id = pelicula.Id} , peliculaDTO);


            //return await Post<PeliculaCreacionDTO, Pelicula, PeliculaDTO>(peliculaCreacionDTO, "GetPeliculaById");
        }

        private void AsignarOrdenActores(Pelicula pelicula)
        {
            if (pelicula.PeliculasActores is not null)
            {
                for (int i = 0; i < pelicula.PeliculasActores.Count; i++)
                {
                    pelicula.PeliculasActores[i].Orden = i;
                }
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromForm] PeliculaCreacionDTO peliculaCreacionDTO)
        {
            var pelicula = await context.Peliculas
                            .Include(p => p.PeliculasActores)
                            .Include(p => p.PeliculasCines)
                            .Include(p => p.PeliculasGeneros)
                            .FirstOrDefaultAsync(p => p.Id == id);
            
            if(pelicula is null)
            {
                return NoContent();
            }

            pelicula = mapper.Map(peliculaCreacionDTO, pelicula);
            
            if( peliculaCreacionDTO.Poster is not null)
            {
                pelicula.Poster = await almacenadorArchivos!.
                    Editar(pelicula.Poster, contenedor, peliculaCreacionDTO.Poster);
            }
            AsignarOrdenActores(pelicula);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {

            return await Delete<Pelicula>(id);
        }
    }
}
