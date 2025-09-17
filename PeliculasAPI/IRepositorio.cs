using PeliculasAPI.Entidades;

namespace PeliculasAPI
{
    public interface IRepositorio
    {

        List<Genero> GetGeneros();

        Task<Genero?> GetGenero(int id);

        void PutGenero(Genero genero);

        bool Existe(string nombre);
    }
}
