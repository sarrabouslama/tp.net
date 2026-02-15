using tp4.Models;

namespace tp4.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        IEnumerable<Movie> GetMoviesWithGenre();
        Movie GetMovieWithGenre(int id);
    }
}