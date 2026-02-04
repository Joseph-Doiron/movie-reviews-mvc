using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Models;
using System.Collections.Generic;
using System.Diagnostics;


namespace MovieReviews.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieReviewsContext _context;

        public HomeController(MovieReviewsContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movie
                .OrderByDescending(m  => m.ReleaseDate)
                .ToListAsync();

            return View(movies);
        }
        // WEBD3000 Sprint 1 check-in: comment added to verify git workflow.
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
