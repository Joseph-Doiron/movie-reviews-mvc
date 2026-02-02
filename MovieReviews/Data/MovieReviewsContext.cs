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
    }
}
