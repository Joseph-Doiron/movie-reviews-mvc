using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;

namespace MovieReviews.Data
{
    public class MovieReviewsContext : DbContext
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
    }
}
