using PeliculasAPI.Validaciones;
using System.ComponentModel.DataAnnotations;


namespace PeliculasAPI.Entidades
{
    public class Genero : IId
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50, ErrorMessage = "Longitud Maxima es {1}")]
        [PrimeraLetraMayuscula]
        public required string Nombre { get; set; }

    }
}


