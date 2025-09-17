using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Servicios;
using PeliculasAPI.Utilidades;
using System.Linq.Expressions;

namespace PeliculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomBaseController : ControllerBase
    {
        private readonly AplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IOutputCacheStore outputCacheStore;
        private readonly string cacheTag;

        public CustomBaseController(AplicationDbContext context, IMapper mapper,
            IOutputCacheStore outputCacheStore, string cacheTag)
        {
            this.context = context;
            this.mapper = mapper;
            this.outputCacheStore = outputCacheStore;
            this.cacheTag = cacheTag;
        }

        protected async Task<List<TDTO>> Get<TEntidad, TDTO>(
            Expression<Func<TEntidad, object>> ordernarPor) where TEntidad : class where TDTO : class
        {
            return await context.Set<TEntidad>()
                .OrderBy(ordernarPor)
                .ProjectTo<TDTO>(mapper.ConfigurationProvider).ToListAsync();
        }

        protected async Task<List<TDTO>> Get<TEntidad, TDTO>(PaginacionDTO paginacionDTO,
            Expression<Func<TEntidad, object>> ordernarPor) where TEntidad : class where TDTO : class
        {
            var queryable = context.Set<TEntidad>().AsQueryable();
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            
            return await queryable
                .OrderBy(ordernarPor)
                .Paginar(paginacionDTO)
                .ProjectTo<TDTO>(mapper.ConfigurationProvider).ToListAsync();
        }

        protected async Task<ActionResult<TDTO>> GetById<TEntidad, TDTO>(int id) 
            where TEntidad : class, IId where TDTO : class, IId
        {

            var entidad = await context.Set<TEntidad>()
                .ProjectTo<TDTO>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (entidad is null)
            {
                return NotFound();
            }

            return entidad;
        }

        protected async Task<IActionResult> Post<TCreacionDTO, TEntidad,TDTO>
            (TCreacionDTO creacionDTO, string rutaRetorno) where TEntidad : class, IId
        {
            var entidad = mapper.Map<TEntidad>(creacionDTO);

            context.Add(entidad);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            var entidadDTO = mapper.Map<TDTO>(entidad);
            return CreatedAtRoute(rutaRetorno, new { id = entidad.Id }, entidadDTO);
        }

        protected async Task<IActionResult> Put<TCreacionDTO, TEntidad>
            (int id, TCreacionDTO creacionDTO) where TEntidad : class, IId
        {
            var existe = await context.Set<TEntidad>().AnyAsync(g => g.Id == id);
            if (!existe)
            {
                return NotFound();
            }

            var entidad = mapper.Map<TEntidad>(creacionDTO);
            entidad.Id = id;
            context.Update(entidad);

            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();
        }

        protected async Task<IActionResult> Delete<TEntidad>(int id) where TEntidad : class, IId
        {
            var registrosBorrados = await context.Set<TEntidad>().Where(g => g.Id == id).ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return NotFound();
            }

            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();
        }
    }
}
