using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(ApplicationDbContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Index
        public IActionResult Index()
        {
            var movies = _db.Movies.Include(m => m.Genre).ToList();

            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(movies);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MovieVM model)
        {
            try
            {
                // Initialize movie if null
                if (model.movie == null)
                {
                    ViewBag.Error = "Movie data is required";
                    ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name");
                    return View(model);
                }

                // Save photo if provided
                if (model.photo != null)
                {
                    // Ensure images directory exists
                    var imagesPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(imagesPath))
                    {
                        Directory.CreateDirectory(imagesPath);
                    }

                    // Save to wwwroot/images/
                    var path = Path.Combine(imagesPath, model.photo.FileName);

                    using (FileStream stream = new FileStream(path, FileMode.Create))
                    {
                        model.photo.CopyTo(stream);
                        stream.Close();
                    }

                    model.movie.ImageFile = model.photo.FileName;  // Store filename
                }

                model.movie.DateAjoutMovie = DateTime.Now;

                _db.Movies.Add(model.movie);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name");
                return View(model);
            }
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var movie = _db.Movies.Find(id);
            if (movie == null)
                return NotFound();

            ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
                return View(movie);
            }

            _db.Movies.Update(movie);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}