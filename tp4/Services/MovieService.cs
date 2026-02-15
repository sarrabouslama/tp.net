using tp4.Models;
using tp4.Repositories;
using tp4.ServiceContracts;

namespace tp4.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IGenericRepository<Genre> _genreRepository;

        public MovieService(IMovieRepository movieRepository, IGenericRepository<Genre> genreRepository)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
        }

        public IEnumerable<Movie> GetAllMovies()
        {
            return _movieRepository.GetAll();
        }

        public Movie GetMovieById(int id)
        {
            return _movieRepository.GetById(id);
        }

        public void AddMovie(Movie movie)
        {
            _movieRepository.Add(movie);
            _movieRepository.SaveChanges();
        }

        public void UpdateMovie(Movie movie)
        {
            _movieRepository.Update(movie);
            _movieRepository.SaveChanges();
        }

        public void DeleteMovie(int id)
        {
            _movieRepository.Delete(id);
            _movieRepository.SaveChanges();
        }

        // LINQ Query 1: Films du genre "Action" avec stock > 0
        public IEnumerable<Movie> GetActionMoviesWithStock()
        {
            return _movieRepository.GetMoviesWithGenre()
                .Where(m => m.Genre.Name == "Action" && m.Stock > 0)
                .ToList();
        }

        // LINQ Query 2: Films ordonnés par date puis par titre
        public IEnumerable<Movie> GetMoviesOrderedByDateAndTitle()
        {
            return _movieRepository.GetAll()
                .OrderBy(m => m.DateAjoutMovie)
                .ThenBy(m => m.Name)
                .ToList();
        }

        // LINQ Query 3: Nombre total de films
        public int GetTotalMovieCount()
        {
            return _movieRepository.GetAll().Count();
        }

        // LINQ Query 5: Films avec leur genre (jointure)
        public IEnumerable<Movie> GetMoviesWithGenre()
        {
            return _movieRepository.GetMoviesWithGenre();
        }

        public IEnumerable<object> GetMoviesWithGenreName()
        {
            var movies = _movieRepository.GetAll();
            var genres = _genreRepository.GetAll();

            var result = from movie in movies
                         join genre in genres on movie.GenreId equals genre.Id
                         select new
                         {
                             MovieTitle = movie.Name,
                             GenreName = genre.Name
                         };

            return result.ToList();
        }

        // LINQ Query 6: Top 3 genres les plus populaires
        public IEnumerable<Genre> GetTop3PopularGenres()
        {
            return _genreRepository.GetAll()
                .OrderByDescending(g => g.Movies.Count)
                .Take(3)
                .ToList();
        }
    }
}