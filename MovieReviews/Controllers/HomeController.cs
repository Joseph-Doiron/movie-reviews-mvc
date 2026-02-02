using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieReviews.Models;
using System.Collections.Generic;


namespace MovieReviews.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        // WEBD3000 Sprint 1 check-in: comment added to verify git workflow.
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult MovieTest()
        {
            List<Movie> movies = new List<Movie>();

            // Movie 1
            Movie movie1 = new Movie();
            movie1.Title = "The Matrix";
            movie1.Synopsis = "A hacker learns the world is a simulated reality.";
            movie1.Genre = "Sci-Fi";
            movie1.Rating = "R";
            movie1.RuntimeHours = 2;
            movie1.RuntimeMinutes = 16;
            movie1.ReleaseDate = new DateTime(1999, 3, 31);

            Movie movie2 = new Movie();
            movie2.Title = "Spirited Away";
            movie2.Synopsis = "A girl gets trapped in a spirit world and must find her way home.";
            movie2.Genre = "Fantasy";
            movie2.Rating = "PG";
            movie2.RuntimeHours = 2;
            movie2.RuntimeMinutes = 5;
            movie2.ReleaseDate = new DateTime(2010, 7, 20);

            // Movie 3
            Movie movie3 = new Movie();
            movie3.Title = "Inception";
            movie3.Synopsis = "A thief enters dreams to steal (and plant) ideas.";
            movie3.Genre = "Thriller";
            movie3.Rating = "PG-13";
            movie3.RuntimeHours = 2;
            movie3.RuntimeMinutes = 28;
            movie3.ReleaseDate = new DateTime(2010, 7, 16);

            movies.Add(movie1);
            movies.Add(movie2);
            movies.Add(movie3);

            return View(movies);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
