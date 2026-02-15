using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp2526.Models
{
    public class Genre
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public List<Movie>? Movies { get; set; }
    }
}