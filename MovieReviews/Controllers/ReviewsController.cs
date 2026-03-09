using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Models;

namespace MovieReviews
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ReviewsController : Controller
    {
        private readonly MovieReviewsContext _context;
        private readonly Microsoft.AspNetCore.Identity.UserManager<Microsoft.AspNetCore.Identity.IdentityUser> _userManager;

        public ReviewsController(MovieReviewsContext context, Microsoft.AspNetCore.Identity.UserManager<Microsoft.AspNetCore.Identity.IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            var movieReviewsContext = _context.Review.Include(r => r.Movie).AsQueryable();

            // If the user is in Admin role show all reviews, otherwise only show the user's reviews
            if (!User.IsInRole("Admin"))
            {
                var userId = _userManager.GetUserId(User);
                movieReviewsContext = movieReviewsContext.Where(r => r.AuthorId == userId);
            }

            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(await movieReviewsContext.ToListAsync());
        }

        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Review
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(review);
        }

        // GET: Reviews/Create
        public IActionResult Create(int? movieId)
        {
            ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", movieId);
            return View();
        }

        // POST: Reviews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MovieId,Score,Content,IsPublished,CreatedDate")] Review review)
        {
            // Autofill CreatedDate when creating a new review
            if (review.CreatedDate == default)
            {
                review.CreatedDate = DateTime.Now;
            }
            // Set the author to the current user
            review.AuthorId = _userManager.GetUserId(User);

            // If publishing, ensure the user doesn't already have a published review for this movie
            if (review.IsPublished)
            {
                var alreadyPublished = await _context.Review.AnyAsync(r => r.MovieId == review.MovieId && r.AuthorId == review.AuthorId && r.IsPublished);
                if (alreadyPublished)
                {
                    ModelState.AddModelError(string.Empty, "You already have a published review for this movie.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", review.MovieId);
            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(review);
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Review.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            // Only the author or an admin can edit
            var userId = _userManager.GetUserId(User);
            if (review.IsPublished)
            {
                return BadRequest("Cannot edit a published review.");
            }

            if (!User.IsInRole("Admin") && review.AuthorId != userId)
            {
                return Forbid();
            }

            ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", review.MovieId);
            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(review);
        }

        // POST: Reviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MovieId,Score,Content,IsPublished,CreatedDate")] Review review)
        {
            if (id != review.Id)
            {
                return NotFound();
            }

            // fetch existing review to check published state
            var existing = await _context.Review.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            if (existing.IsPublished)
            {
                // once published, reviews cannot be edited
                return BadRequest("Cannot edit a published review.");
            }

            // Only the author or an admin can edit
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && existing.AuthorId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.Id))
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

            ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", review.MovieId);
            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Review
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return BadRequest("Cannot delete a published review.");
            }

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && review.AuthorId != userId)
            {
                return Forbid();
            }

            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Review.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return BadRequest("Cannot delete a published review.");
            }
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && review.AuthorId != userId)
            {
                return Forbid();
            }

            _context.Review.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReviewExists(int id)
        {
            return _context.Review.Any(e => e.Id == id);
        }

        // GET: Reviews/Publish/5
        public async Task<IActionResult> Publish(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Review
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return BadRequest("Review is already published.");
            }

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && review.AuthorId != userId)
            {
                return Forbid();
            }

            return View(review);
        }

        // POST: Reviews/Publish/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishConfirmed(int id)
        {
            var review = await _context.Review.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return BadRequest("Review is already published.");
            }

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && review.AuthorId != userId)
            {
                return Forbid();
            }

            // ensure author does not already have another published review for the same movie
            var hasOtherPublished = await _context.Review.AnyAsync(r => r.Id != id && r.MovieId == review.MovieId && r.AuthorId == review.AuthorId && r.IsPublished);
            if (hasOtherPublished)
            {
                return BadRequest("You already have a published review for this movie.");
            }

            review.IsPublished = true;
            _context.Update(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
