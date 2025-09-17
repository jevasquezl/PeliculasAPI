using Microsoft.EntityFrameworkCore;
using PeliculasAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace PeliculasAPI.Entidades
{
    public class Pelicula : IId
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(300, ErrorMessage = "Longitud Maxima es {1}")]
        [PrimeraLetraMayuscula]
        public required string Titulo { get; set; }
        public bool EnCines { get; set; }
        public DateTime FechaEstreno { get; set; }
        [Unicode(false)]
        public string? Poster { get; set; }
        public List<PeliculaGenero> PeliculasGeneros { get; set; } = new List<PeliculaGenero>();
        public List<PeliculaCine> PeliculasCines { get; set; } = new List<PeliculaCine>();
        public List<PeliculaActor> PeliculasActores { get; set; } = new List<PeliculaActor>();


    }
}
