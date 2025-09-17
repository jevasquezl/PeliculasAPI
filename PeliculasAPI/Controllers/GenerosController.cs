using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Utilidades;
using System.Security.Cryptography.Xml;

namespace PeliculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "admin")]

    public class GenerosController : CustomBaseController
    {
        //private readonly IRepositorio repositorio;
        private readonly IOutputCacheStore outputCacheStore;
        //private readonly IConfiguration configuration;
        private readonly AplicationDbContext context;
        private readonly IMapper mapper;
        private const string cacheTag = "generos";
        public GenerosController(IOutputCacheStore outputCacheStore,
                AplicationDbContext context,
                IMapper mapper
            ): base(context, mapper, outputCacheStore, cacheTag)
        {
            this.outputCacheStore = outputCacheStore;
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<List<GeneroDTO>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {
            //var repositorio = new RepositorioEnMemoria();
            //var generos = repositorio.GetGeneros();
            //return generos;

            //var generos = await context.Generos.ToListAsync();

            //var generosDTO = new List<GeneroDTO>();
            //foreach (var item in generos)
            //{
            //    generosDTO.Add(
            //        new GeneroDTO { Id = item.Id, Nombre = item.Nombre }
            //        );
            //}

            //var generosDTO = mapper.Map<List<GeneroDTO>>(generos);

            //return generosDTO;

            //Otra forma
            //await HttpContext.InsertarParametrosPaginacionEnCabecera(context.Generos);
            //return await context.Generos
            //    .OrderBy(g => g.Nombre)
            //    .Paginar(paginacionDTO)
            //    .ProjectTo<GeneroDTO>(mapper.ConfigurationProvider).ToListAsync();

            return await Get<Genero, GeneroDTO>(paginacionDTO, ordernarPor: g => g.Nombre);
        }

        [HttpGet("Todos")]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        [AllowAnonymous]
        public async Task<List<GeneroDTO>> Get()
        {

            return await Get<Genero, GeneroDTO>(ordernarPor: g => g.Nombre);
        }

        [HttpGet("{id:int}", Name = "GetGeneroById")]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<ActionResult<GeneroDTO>> GetGeneroById(int id)
        {
            //var repositorio = new RepositorioEnMemoria();
            //var genero = await repositorio.GetGenero(id);

            //var genero1 = await context.Generos.
            //    ProjectTo<GeneroDTO>(mapper.ConfigurationProvider).
            //    FirstOrDefaultAsync(g => g.Id == id);

            //Otra Forma
            //var genero = await context.Generos.FirstOrDefaultAsync(g => g.Id == id);
            //if (genero is null)
            //{
            //    return NotFound();
            //}

            ////var generosDTO = new GeneroDTO { Id = genero.Id, Nombre = genero.Nombre };

            //var generosDTO = mapper.Map<GeneroDTO>(genero);

            //return Ok(generosDTO);
            return await GetById<Genero, GeneroDTO>(id);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] GeneroCreacionDTO generoCreacionDTO)
        {
            //var repositorio = new RepositorioEnMemoria();
            //var existe = repositorio.Existe(genero.Nombre);
            //if(existe)
            //{
            //    return BadRequest($" Ya existe nombre {genero.Nombre}");
            //}
            //repositorio.PutGenero(genero);

            //await outputCacheStore.EvictByTagAsync("generos", default);


            //var genero = new Genero { Nombre = generoCreacionDTO.Nombre };

            //Otra forma
            //var genero = mapper.Map<Genero>(generoCreacionDTO);
            //context.Add(genero);
            //await context.SaveChangesAsync();
            //await outputCacheStore.EvictByTagAsync("generos", default);
            //var generoDTO = mapper.Map<GeneroDTO>(genero);
            //return CreatedAtRoute("GetGeneroById", new { id = genero.Id }, generoDTO);

            return await Post<GeneroCreacionDTO, Genero, GeneroDTO>(generoCreacionDTO, "GetGeneroById");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] GeneroCreacionDTO generoCreacionDTO)
        {
            //var existe = await context.Generos.AnyAsync(g => g.Id == id);
            //if (!existe)
            //{
            //    return NotFound();
            //}

            //var genero = mapper.Map<Genero>(generoCreacionDTO);
            //genero.Id = id;
            //context.Update(genero);

            //await context.SaveChangesAsync();
            //await outputCacheStore.EvictByTagAsync(cacheTag, default);
            //return NoContent();

            return await Put<GeneroCreacionDTO, Genero>(id, generoCreacionDTO);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var genero1 = await context.Generos.Where(g => g.Id == id).ExecuteDeleteAsync();
            //var genero = await context.Generos.FirstOrDefaultAsync(g => g.Id == id);
            //if (genero is null)
            //{
            //    return NotFound();
            //}

            //context.Remove(genero);
            //await context.SaveChangesAsync();
            //await outputCacheStore.EvictByTagAsync(cacheTag, default);

            //return NoContent();
            return await Delete<Genero>(id);
        }

    }
}
