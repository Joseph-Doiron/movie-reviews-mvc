using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieReviews.Data
{
    public class MovieReviewsContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {  
        // Constructor
        public MovieReviewsContext (DbContextOptions<MovieReviewsContext> options)
            : base(options)
        {
        }

        //DB Sets
        public DbSet<MovieReviews.Models.Movie> Movie { get; set; } = default!;
        public DbSet<MovieReviews.Models.Genre> Genre { get; set; } = default!;
        public DbSet<MovieReviews.Models.Rating> Rating { get; set; } = default!;
        public DbSet<MovieReviews.Models.Review> Review { get; set; } = default!;
        public DbSet<MovieReviews.Models.UserProfile> UserProfile { get; set; } = default!;
    }
}
