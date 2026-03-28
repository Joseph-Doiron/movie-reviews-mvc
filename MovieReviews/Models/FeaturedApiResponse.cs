namespace MovieReviews.Models
{
    // Used to deserialize the API response from /api/movies/featured
    public class FeaturedApiResponse
    {
        public FeaturedMovieApiData? Movie { get; set; }
        public FeaturedReviewApiData? LatestReview { get; set; }
    }

    public class FeaturedMovieApiData
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string? CoverCoverImg { get; set; }
        public int RuntimeHours { get; set; }
        public int RuntimeMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int GenreId { get; set; }
        public int RatingId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public string RatingName { get; set; } = string.Empty;
    }

    public class FeaturedReviewApiData
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string? AuthorId { get; set; }
        public string? CriticName { get; set; }
        public int Score { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
