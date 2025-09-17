using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Utilidades;

namespace PeliculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "admin")]

    public class CinesController: CustomBaseController
    {
        private readonly IOutputCacheStore outputCacheStore;
        private readonly AplicationDbContext context;
        private readonly IMapper mapper;
        public const string cacheTag = "cines";

        public CinesController(IOutputCacheStore outputCacheStore,
                AplicationDbContext context,
                IMapper mapper
            ) : base(context, mapper, outputCacheStore, cacheTag)
        {
            this.outputCacheStore = outputCacheStore;
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<List<CineDTO>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {
            return await Get<Cine, CineDTO>(paginacionDTO, ordernarPor: c => c.Nombre);
        }

        [HttpGet("{id:int}", Name = "GetCineById")]
        [OutputCache(Tags = [cacheTag], PolicyName = nameof(PoliticaCacheSinAutenticacion))]
        public async Task<ActionResult<CineDTO>> GetCineById(int id)
        {
            return await GetById<Cine, CineDTO>(id);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CineCreacionDTO cineCreacionDTO)
        {
            return await Post<CineCreacionDTO, Cine, CineDTO>(cineCreacionDTO, "GetCineById");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] CineCreacionDTO cineCreacionDTO)
        {
            return await Put<CineCreacionDTO, Cine>(id, cineCreacionDTO);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {

            return await Delete<Cine>(id);
        }
    }
}
