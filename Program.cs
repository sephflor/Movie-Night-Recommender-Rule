using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_16
{
    internal class Program
    {
        private static readonly HashSet<string> AllowedRatings = new HashSet<string>
        {
            "G", "PG", "PG-13", "R", "NC-17"
        };

        public class Movie
        {
            public string Title { get; }
            public string Rating { get; }
            public int Duration { get; }
            public List<string> Tags { get; }
            public int RatingScore { get; }

            public Movie(string title, string rating, int duration, List<string> tags, int ratingScore)
            {
                if (!AllowedRatings.Contains(rating))
                    throw new ArgumentException($"Invalid rating: {rating}");

                Title = title;
                Rating = rating;
                Duration = duration;
                Tags = tags ?? new List<string>();
                RatingScore = ratingScore;
            }
        }

        public static List<Movie> FilterMovies(
           List<Movie> catalog,
           int maxDuration,
           HashSet<string> allowedRatings,
           string moodTag)
        {
            return catalog
                .Where(m => m.Duration <= maxDuration)
                .Where(m => allowedRatings.Contains(m.Rating))
                .Where(m => m.Tags.Contains(moodTag, StringComparer.OrdinalIgnoreCase))
                .ToList();
        }

        public static Movie RecommendMovie(List<Movie> filteredMovies)
        {
            if (filteredMovies == null || filteredMovies.Count == 0)
                return null;

            return filteredMovies
                .OrderByDescending(m => m.RatingScore)
                .ThenBy(m => m.Title)
                .First();
        }

        public static bool IsValidRating(string rating)
        {
            return AllowedRatings.Contains(rating);
        }

        static void Main(string[] args)
        {
            var catalog = new List<Movie>
            {
                new Movie("Finding Nemo", "G", 100, new List<string>{"funny", "adventure"}, 85),
                new Movie("Inception", "PG-13", 148, new List<string>{"thriller", "mind-bending"}, 92),
                new Movie("The Godfather", "R", 175, new List<string>{"drama", "classic"}, 98),
                new Movie("Toy Story", "G", 81, new List<string>{"funny", "family"}, 90),
                new Movie("Joker", "R", 122, new List<string>{"drama", "dark"}, 88)
            };

            int maxDuration = 120;
            var allowedRatings = new HashSet<string> { "G", "PG", "PG-13" };
            string mood = "funny";

            var filtered = FilterMovies(catalog, maxDuration, allowedRatings, mood);
            var recommended = RecommendMovie(filtered);

            Console.WriteLine("Recommended Movie:");
            if (recommended != null)
            {
                Console.WriteLine($"{recommended.Title} ({recommended.Rating}, {recommended.Duration} min) - Score: {recommended.RatingScore}");
            }
            else
            {
                Console.WriteLine("No movies match your preferences.");
            }
        }
    }
}