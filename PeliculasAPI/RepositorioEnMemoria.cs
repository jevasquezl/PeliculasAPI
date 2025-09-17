using PeliculasAPI.Entidades;
using System.Reflection.Metadata.Ecma335;

namespace PeliculasAPI
{
    public class RepositorioEnMemoria: IRepositorio
    {
        private List<Genero> _generos;

        public RepositorioEnMemoria()
        {
            _generos = new List<Genero>
            {
                new Genero{ Id = 1, Nombre ="Comedia"},
                new Genero{ Id = 2, Nombre="Accion"},
                new Genero{ Id = 3 ,Nombre="Drama"}
            };
        }

        public List<Genero> GetGeneros() { return _generos; }

        public async Task<Genero?> GetGenero(int id)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            return _generos.FirstOrDefault(x => x.Id == id);
        }

        public void PutGenero(Genero genero)
        {
            _generos.Add(genero);
        }

        public bool Existe(string nombre)
        {
            return _generos.Any(g => g.Nombre == nombre);
        }

    }
}
