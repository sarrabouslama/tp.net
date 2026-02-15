using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Models;
using System.Text.Json;

namespace AspCoreFirstApp2526.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie>? Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Movie-Genre relationship
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId);

            // Seed Genres first
            string genreJson = System.IO.File.ReadAllText("Genres.json");
            List<Genre> genres = JsonSerializer.Deserialize<List<Genre>>(genreJson);

            foreach (Genre g in genres)
            {
                modelBuilder.Entity<Genre>().HasData(g);
            }

            // Seed Movies
            string movJson = System.IO.File.ReadAllText("Movies.json");
            List<Movie> movies = JsonSerializer.Deserialize<List<Movie>>(movJson);

            foreach (Movie m in movies)
            {
                modelBuilder.Entity<Movie>().HasData(m);
            }
        }
    }
}