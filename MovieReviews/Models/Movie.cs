using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; 
        public string Synopsis { get; set; } = string.Empty;

        //public string Genre { get; set; } = string.Empty;
        //public string Rating { get; set; } = string.Empty;

        [Display(Name = "Cover Image Url")]
        public string? CoverCoverImg {  get; set; } 

        [Display(Name = "Runtime")]
        public int RuntimeHours { get; set; }

        [Display(Name = "Runtime Minutes")]
        public int RuntimeMinutes { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; } 

        [Display(Name = "Date Created")]
        public DateTime CreatedDate { get; set; }

        public int GenreId { get; set; }

        [ValidateNever]
        public Genre Genre { get; set; } = null!;

        public int RatingId { get; set; }

        [ValidateNever]
        public Rating Rating { get; set; } = null!;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();



    }
}