using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; 
        public string Synopsis { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;

        [Display(Name = "Cover Image")]
        public string? CoverImg {  get; set; }

        [Display(Name = "Runtime")]
        public int RuntimeHours { get; set; }

        [Display(Name = "Runtime Minutes")]
        public int RuntimeMinutes { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; } 

        [Display(Name = "Date Created")]
        public DateTime CreatedDate { get; set; }


    }
}

//GOALS: 1: Make CoverImg not required. DONE 2: Autofill CreatedDate, then hide from form. DONE 3: Get rid of the time part of ReleaseDate, if possible. DONE 4: Link Views. DONE Maybe do this earlier.
// 5: Begin really cleaning up views.

//NEW GOALS: 1: Clean up fields, Combine RuntimeHours and RuntimeMinutes, Fix display names. DONE 2: Clean up navbar and links. DONE 3: Create "Cards" to display movies. 
