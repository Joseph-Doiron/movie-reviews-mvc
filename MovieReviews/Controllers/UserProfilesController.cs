using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Models;
using System.Security.Claims;

namespace MovieReviews.Controllers
{
    [Authorize]
    public class UserProfilesController : Controller
    {
        private readonly MovieReviewsContext _context;
        private readonly string _userId;

        public UserProfilesController(MovieReviewsContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: UserProfiles/Edit
        public async Task<IActionResult> Edit()
        {
            var userProfile = await _context.UserProfile.FirstOrDefaultAsync(m => m.Id == _userId);

            userProfile ??= new UserProfile { Id = _userId };

            return View(userProfile);
        }

        // POST: UserProfiles/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Name")] UserProfile userProfile)
        {
            if (ModelState.IsValid)
            {
                if (UserProfileExists(userProfile.Id))
                {
                    _context.Update(userProfile);
                }
                else
                {
                    _context.Add(userProfile);
                }

                await _context.SaveChangesAsync();

                ViewData["Message"] = "Display profile updated!";
            }

            return View(userProfile);
        }

        private bool UserProfileExists(string id)
        {
            return _context.UserProfile.Any(e => e.Id == id);
        }
    }
}
