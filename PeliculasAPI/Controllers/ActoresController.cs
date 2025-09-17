using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Servicios;
using PeliculasAPI.Utilidades;

namespace PeliculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "admin")]
    public class ActoresController: CustomBaseController
    {
        private readonly AplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IOutputCacheStore outputCacheStore;
        private readonly IAlmacenadorArchivos almacenadorArchivos;
        private const string cacheTag = "actores";
        private readonly string contenedor = "actores";
        public ActoresController(AplicationDbContext context, IMapper mapper,
            IOutputCacheStore outputCacheStore, IAlmacenadorArchivos almacenadorArchivos)
            : base(context, mapper, outputCacheStore, cacheTag)
        {
            this.context = context;
            this.mapper = mapper;
            this.outputCacheStore = outputCacheStore;
            this.almacenadorArchivos = almacenadorArchivos;
        }

        [HttpGet]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<List<ActorDTO>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {

            //await HttpContext.InsertarParametrosPaginacionEnCabecera(context.Actores);
            //return await context.Actores
            //    .OrderBy(g => g.Nombre)
            //    .Paginar(paginacionDTO)
            //    .ProjectTo<ActorDTO>(mapper.ConfigurationProvider).ToListAsync();
            return await Get<Actor, ActorDTO>(paginacionDTO, ordernarPor: g => g.Nombre);
        }

        [HttpGet("{nombre}")]
        public async Task<ActionResult<List<PeliculaActorDTO>>> Get(string nombre)
        {
            return await context.Actores.Where(x => x.Nombre.Contains(nombre))
                .ProjectTo<PeliculaActorDTO>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        [HttpGet("{id:int}", Name = "GetActorById")]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<ActionResult<ActorDTO>> GetActorById(int id)
        {

            //var actor = await context.Actores.FirstOrDefaultAsync(g => g.Id == id);
            //if (actor is null)
            //{
            //    return NotFound();
            //}

            //var actorDTO = mapper.Map<ActorDTO>(actor);

            //return Ok(actorDTO);
            return await GetById<Actor, ActorDTO>(id);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] ActorCreacionDTO actorCreacionDTO)
        {
            var actor = mapper.Map<Actor>(actorCreacionDTO);

            if (actorCreacionDTO.Foto is not null)
            {
                actor.Foto = await almacenadorArchivos.Almacenar(contenedor, actorCreacionDTO.Foto);
            }

            context.Add(actor);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            var actorDTO = mapper.Map<ActorDTO>(actor);
            return CreatedAtRoute("GetActorById", new { id = actor.Id }, actorDTO);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromForm] ActorCreacionDTO actorCreacionDTO)
        {
            var actor = await context.Actores.FirstOrDefaultAsync(g => g.Id == id);
            if (actor is null)
            {
                return NotFound();
            }

            actor = mapper.Map(actorCreacionDTO, actor);
            if (actorCreacionDTO.Foto is not null)
            {
                actor.Foto = await almacenadorArchivos.Editar(actor.Foto, contenedor, actorCreacionDTO.Foto);
            }


            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var genero1 = await context.Generos.Where(g => g.Id == id).ExecuteDeleteAsync();
            //var actor = await context.Actores.FirstOrDefaultAsync(g => g.Id == id);
            //if (actor is null)
            //{
            //    return NotFound();
            //}

            //context.Remove(actor);
            //await context.SaveChangesAsync();
            //await outputCacheStore.EvictByTagAsync(cacheTag , default);

            //return NoContent();
            return await Delete<Actor>(id);
        }
    }
}
