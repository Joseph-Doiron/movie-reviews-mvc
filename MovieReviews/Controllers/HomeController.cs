using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;


namespace MovieReviews.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieReviewsContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;

        public HomeController(MovieReviewsContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = configuration["MovieReviewsApiBaseUrl"] ?? "http://localhost:5148";
        }


        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeIndexViewModel();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiBaseUrl}/api/movies/featured");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var featured = JsonSerializer.Deserialize<List<FeaturedApiResponse>>(json, options);

                    if (featured != null)
                    {
                        foreach (var item in featured)
                        {
                            viewModel.FeaturedMovies.Add(new FeaturedMovieViewModel
                            {
                                MovieId = item.Movie?.Id ?? 0,
                                Title = item.Movie?.Title ?? string.Empty,
                                Synopsis = item.Movie?.Synopsis ?? string.Empty,
                                CoverCoverImg = item.Movie?.CoverCoverImg,
                                GenreName = item.Movie?.GenreName ?? string.Empty,
                                RatingName = item.Movie?.RatingName ?? string.Empty,
                                ReviewScore = item.LatestReview?.Score,
                                ReviewContent = item.LatestReview?.Content,
                                CriticName = item.LatestReview?.CriticName,
                                CriticAuthorId = item.LatestReview?.AuthorId
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // API unavailable — show error message for debugging
                ViewBag.ApiError = ex.Message;
            }

            return View(viewModel);
        }


        // Browse all movies (moved from old home page)
        public async Task<IActionResult> AllMovies(string q)
        {
            var moviesQuery = _context.Movie
                .Include("Genre")
                .Include("Rating")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                moviesQuery = moviesQuery.Where(m => m.Title.Contains(q) || m.Synopsis.Contains(q));
                ViewBag.SearchQuery = q;
            }

            var movies = await moviesQuery
                .OrderByDescending(m => m.ReleaseDate)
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
