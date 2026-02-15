using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;
        
        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }
        
        // GET: Index
        public IActionResult Index()
        {
            var genres = _db.Genres.ToList();
            return View(genres);
        }
        
        // GET: Create
        public IActionResult Create()
        {
            return View();
        }
        
        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Genre genre)
        {
            if (ModelState.IsValid)
            {
                genre.Id = Guid.NewGuid();
                _db.Genres.Add(genre);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }
        /* 
        // GET: Edit
        public IActionResult Edit(Guid id)
        {
            var genre = _db.Genres.Find(id);
            if (genre == null)
                return NotFound();
                
            return View(genre);
        }
        
        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Genre genre)
        {
            if (ModelState.IsValid)
            {
                _db.Genres.Update(genre);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }
        
        // GET: Delete
        public IActionResult Delete(Guid id)
        {
            var genre = _db.Genres.Find(id);
            if (genre == null)
                return NotFound();
                
            return View(genre);
        }
        
        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var genre = _db.Genres.Find(id);
            if (genre != null)
            {
                _db.Genres.Remove(genre);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        } */
    }
}