using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp2526.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        public string Name { get; set; } = string.Empty;

        // Foreign key
        [Required(ErrorMessage = "Le genre est requis")]
        public Guid GenreId { get; set; }

        // Navigation property
        public Genre? Genre { get; set; }
    }
}