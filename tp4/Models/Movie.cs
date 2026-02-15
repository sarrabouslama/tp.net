using System.ComponentModel.DataAnnotations;

namespace tp4.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? ImageFile { get; set; }
        public DateTime? DateAjoutMovie { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock must be a positive number")]
        public int Stock { get; set; }

        // Foreign key
        public Guid GenreId { get; set; }

        // Navigation property
        public Genre Genre { get; set; }
    }
}