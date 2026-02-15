using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        // GET: Index
        public IActionResult Index()
        {
            List<Movie> movies = new List<Movie>()
            {
                new Movie { Id = 1, Name = "Movie 1" },
                new Movie { Id = 2, Name = "Movie 2" },
                new Movie { Id = 3, Name = "Movie 3" },
                new Movie { Id = 4, Name = "Movie 4" }
            };
            return View(movies);
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            return Content("Test Id: " + id);
        }

        // Convention-based routing
        public IActionResult ByReleaseConvention(int year, int month)
        {
            return Content($"Year: {year}, Month: {month}");
        }

        // Attribute routing
        [Route("Movie/released/{year}/{month}")]
        public IActionResult ByRelease(int year, int month)
        {
            return Content($"Released - Year: {year}, Month: {month}");
        }

        // Customer and Movies
        public IActionResult CustomerMovies()
        {
            var viewModel = new MovieCustomerVM
            {
                Customer = new Customer { Id = 1, Name = "Customer 1" },
                Movies = new List<Movie>
                {
                    new Movie { Id = 1, Name = "Movie 1" },
                    new Movie { Id = 2, Name = "Movie 2" },
                    new Movie { Id = 3, Name = "Movie 3" },
                }
            };
            return View(viewModel);
        }

        // Details
        public IActionResult Details(int id)
        {
            var movies = new List<Movie>
            {
                new Movie { Id = 1, Name = "Movie 1" },
                new Movie { Id = 2, Name = "Movie 2" },
                new Movie { Id = 3, Name = "Movie 3" },
                new Movie { Id = 4, Name = "Movie 4" }
            };
            
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
                
            return View(movie);
        }
    }
}