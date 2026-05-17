using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }

            context.Movie.AddRange(
                // --- Assignment: 3+ personal favorite movies ---
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    ReleaseDate = DateTime.Parse("1994-9-23"),
                    Genre = "Drama",
                    Price = 9.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    ReleaseDate = DateTime.Parse("2008-7-18"),
                    Genre = "Action",
                    Price = 12.99M,
                    Rating = "PG13"
                },
                new Movie
                {
                    Title = "Inception",
                    ReleaseDate = DateTime.Parse("2010-7-16"),
                    Genre = "Scifi",
                    Price = 11.99M,
                    Rating = "PG13"
                },
                new Movie
                {
                    Title = "Interstellar",
                    ReleaseDate = DateTime.Parse("2014-11-7"),
                    Genre = "Scifi",
                    Price = 10.99M,
                    Rating = "PG13"
                },
                new Movie
                {
                    Title = "Parasite",
                    ReleaseDate = DateTime.Parse("2019-5-30"),
                    Genre = "Thriller",
                    Price = 10.99M,
                    Rating = "R"
                }
            );
            context.SaveChanges();
        }
    }
}
