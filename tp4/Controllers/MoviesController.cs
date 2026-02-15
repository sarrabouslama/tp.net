using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tp4.Models;
using tp4.ServiceContracts;
using tp4.ViewModels;

namespace tp4.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(IMovieService movieService, IWebHostEnvironment webHostEnvironment)
        {
            _movieService = movieService;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Index
        public IActionResult Index()
        {
            var movies = _movieService.GetMoviesWithGenre();
            return View(movies);
        }

        // GET: Details
        public IActionResult Details(int id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MovieVM model, IFormFile photo)
        {
            if (photo == null)
                return Content("File not uploaded");

            try
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", photo.FileName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }

                model.movie.ImageFile = photo.FileName;
                model.movie.DateAjoutMovie = DateTime.Now;

                _movieService.AddMovie(model.movie);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (!ModelState.IsValid)
                return View(movie);

            _movieService.UpdateMovie(movie);
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _movieService.DeleteMovie(id);
            return RedirectToAction(nameof(Index));
        }

        // LINQ Examples
        public IActionResult ActionMoviesWithStock()
        {
            var movies = _movieService.GetActionMoviesWithStock();
            return View("Index", movies);
        }

        public IActionResult MoviesOrderedByDate()
        {
            var movies = _movieService.GetMoviesOrderedByDateAndTitle();
            return View("Index", movies);
        }

        public IActionResult MovieCount()
        {
            var count = _movieService.GetTotalMovieCount();
            return Content($"Total movies: {count}");
        }
    }
}