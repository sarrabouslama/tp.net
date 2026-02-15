using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        
        public MovieController(ApplicationDbContext db)
        {
            _db = db;
        }
        
        // GET: Index
        public IActionResult Index()
        {
            var movies = _db.Movies.Include(m => m.Genre).ToList();
            return View(movies);
        }
        
        // GET: Details
        public IActionResult Details(int id)
        {
            var movie = _db.Movies.Include(m => m.Genre).FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
                
            return View(movie);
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
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _db.Movies.Add(movie);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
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
            if (ModelState.IsValid)
            {
                _db.Movies.Update(movie);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }
        
        // GET: Delete
        public IActionResult Delete(int id)
        {
            var movie = _db.Movies.Include(m => m.Genre).FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
                
            return View(movie);
        }
        
        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _db.Movies.Find(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}