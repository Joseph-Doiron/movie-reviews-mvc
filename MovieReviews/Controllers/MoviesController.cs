using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Models;
using MovieReviews.Services;

namespace MovieReviews.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class MoviesController : Controller
    {
        private readonly MovieReviewsContext _context;
        private readonly AzureBlobServices _azureBlobServices;


        public MoviesController(MovieReviewsContext context, AzureBlobServices azureBlobServices)
        {
            _context = context;
            _azureBlobServices = azureBlobServices;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movie
                .Include("Genre")
                .Include("Rating")  
                .ToListAsync();

            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .Include("Genre")
                .Include("Rating")
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            // count published reviews for this movie
            var publishedCount = await _context.Review
                .Where(r => r.MovieId == id && r.IsPublished)
                .CountAsync();
            ViewBag.PublishedReviewsCount = publishedCount;

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            var genres = _context.Genre.ToList();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name");

            var ratings = _context.Rating.ToList();
            ViewData["RatingId"] = new SelectList(ratings, "Id", "Name");

            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Synopsis,GenreId,RatingId,RuntimeHours,RuntimeMinutes,ReleaseDate")] Movie movie, IFormFile CoverCoverImg)
        {
            //Set The created date automatically
            movie.CreatedDate = DateTime.Now;

            if (ModelState.IsValid)
            {
                string filename = CoverCoverImg.FileName;

                string blobUrl = await _azureBlobServices.UploadFileAsync(CoverCoverImg, filename);

                movie.CoverCoverImg = blobUrl;

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var genres = _context.Genre.ToList();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);

            var ratings = _context.Rating.ToList();
            ViewData["RatingId"] = new SelectList(ratings, "Id", "Name", movie.RatingId);

            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            var genres = _context.Genre.ToList();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);

            var ratings = _context.Rating.ToList();
            ViewData["RatingId"] = new SelectList(ratings, "Id", "Name", movie.RatingId);

            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Synopsis,GenreId,RatingId,RuntimeHours,RuntimeMinutes,ReleaseDate,CreatedDate")] Movie movie, IFormFile CoverCoverImg)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // handle cover image upload if a new file was provided
                    if (CoverCoverImg != null && CoverCoverImg.Length > 0)
                    {
                        string filename = CoverCoverImg.FileName;
                        string blobUrl = await _azureBlobServices.UploadFileAsync(CoverCoverImg, filename);
                        movie.CoverCoverImg = blobUrl;
                    }
                    else
                    {
                        // preserve existing cover image when no new file uploaded
                        var existing = await _context.Movie.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
                        if (existing != null)
                        {
                            movie.CoverCoverImg = existing.CoverCoverImg;
                        }
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            var genres = _context.Genre.ToList();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);

            var ratings = _context.Rating.ToList();
            ViewData["RatingId"] = new SelectList(ratings, "Id", "Name", movie.RatingId);

            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
            {
                _context.Movie.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
