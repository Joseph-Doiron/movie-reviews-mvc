namespace MovieReviews.Models
{
    public class FeaturedMovieViewModel
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string? CoverCoverImg { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public string RatingName { get; set; } = string.Empty;

        // Most recent published review
        public int? ReviewScore { get; set; }
        public string? ReviewContent { get; set; }
        public string? CriticName { get; set; }
        public string? CriticAuthorId { get; set; }
    }
}
