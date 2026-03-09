using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int MovieId { get; set; }

        public Movie? Movie { get; set; }

        // The user who created this review
        public string? AuthorId { get; set; }

        [Range (0, 5)]
        public int Score { get; set; }

        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public Boolean IsPublished { get; set; } = false;

        [Display(Name = "Date Created")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
