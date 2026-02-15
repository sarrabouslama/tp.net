using tp4.Models;

namespace tp4.ServiceContracts
{
    public interface IMovieService
    {
        IEnumerable<Movie> GetAllMovies();
        Movie GetMovieById(int id);
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(int id);
        IEnumerable<Movie> GetActionMoviesWithStock();
        IEnumerable<Movie> GetMoviesOrderedByDateAndTitle();
        int GetTotalMovieCount();
        IEnumerable<Movie> GetMoviesWithGenre();
        IEnumerable<object> GetMoviesWithGenreName();
        IEnumerable<Genre> GetTop3PopularGenres();
    }
}