using PeliculasAPI.Entidades;

namespace PeliculasAPI.DTOs
{
    public class PeliculaDTO: IId
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public bool EnCines { get; set; }
        public DateTime FechaEstreno { get; set; }
        public string? Poster { get; set; }
        public double PromedioVoto { get; set; }
        public int VotoUsuario { get; set; }
    }
}
